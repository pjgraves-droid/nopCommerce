using FluentAssertions;
using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Tax;
using Nop.Data;
using Nop.Plugin.Tax.Avalara;
using Nop.Plugin.Tax.Avalara.Controllers;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Tests.Nop.Services.Tests;
using NUnit.Framework;

namespace Nop.Tests.Nop.Plugin.Tests.Tax;

[TestFixture]
public class AvalaraAddressValidationControllerTests : ServiceTest
{
    private IAddressService _addressService;
    private ICustomerService _customerService;
    private IGenericAttributeService _genericAttributeService;
    private IRepository<CustomerAddressMapping> _customerAddressMappingRepository;
    private IRepository<Order> _orderRepository;
    private IStoreContext _storeContext;
    private IWorkContext _workContext;
    private TaxSettings _taxSettings;
    private AddressValidationController _controller;
    private Customer _customer;

    [OneTimeSetUp]
    public async Task SetUp()
    {
        _addressService = GetService<IAddressService>();
        _customerService = GetService<ICustomerService>();
        _genericAttributeService = GetService<IGenericAttributeService>();
        _customerAddressMappingRepository = GetService<IRepository<CustomerAddressMapping>>();
        _orderRepository = GetService<IRepository<Order>>();
        _storeContext = GetService<IStoreContext>();
        _workContext = GetService<IWorkContext>();
        _taxSettings = GetService<TaxSettings>();

        _controller = new AddressValidationController(_addressService, _customerService, _genericAttributeService,
            _customerAddressMappingRepository, _orderRepository, _storeContext, _workContext, _taxSettings);

        _customer = await _workContext.GetCurrentCustomerAsync();
    }

    private async Task<Address> GetOtherCustomerAddressAsync()
    {
        var mapping = _customerAddressMappingRepository.Table.First(m => m.CustomerId != _customer.Id);
        return await _addressService.GetAddressByIdAsync(mapping.AddressId);
    }

    private int GetOrderAddressId()
    {
        return _orderRepository.Table.First(o => o.CustomerId != _customer.Id).BillingAddressId;
    }

    private async Task<int> GetStoreIdAsync()
    {
        return (await _storeContext.GetCurrentStoreAsync()).Id;
    }

    private async Task AssertNotLinkedAsync(int addressId, int? billingAddressId, int? shippingAddressId)
    {
        (await _customerService.GetCustomerAddressAsync(_customer.Id, addressId)).Should().BeNull();

        var customer = await _customerService.GetCustomerByIdAsync(_customer.Id);
        customer.BillingAddressId.Should().Be(billingAddressId);
        customer.ShippingAddressId.Should().Be(shippingAddressId);
    }

    [Test]
    [TestCase(true)]
    [TestCase(false)]
    public async Task CannotUseOtherCustomerAddress(bool isNewAddress)
    {
        var address = await GetOtherCustomerAddressAsync();
        var (billing, shipping) = (_customer.BillingAddressId, _customer.ShippingAddressId);
        var mappingCount = _customerAddressMappingRepository.Table.Count();

        await _controller.UseValidatedAddress(address.Id, isNewAddress);

        await AssertNotLinkedAsync(address.Id, billing, shipping);
        _customerAddressMappingRepository.Table.Count().Should().Be(mappingCount);
    }

    [Test]
    [TestCase(true)]
    [TestCase(false)]
    public async Task CannotUseOrderAddress(bool isNewAddress)
    {
        var addressId = GetOrderAddressId();
        var (billing, shipping) = (_customer.BillingAddressId, _customer.ShippingAddressId);
        var mappingCount = _customerAddressMappingRepository.Table.Count();

        await _controller.UseValidatedAddress(addressId, isNewAddress);

        await AssertNotLinkedAsync(addressId, billing, shipping);
        _customerAddressMappingRepository.Table.Count().Should().Be(mappingCount);
    }

    [Test]
    public async Task CannotUseStoredAddressIdThatIsAlreadyInUse()
    {
        var storeId = await GetStoreIdAsync();
        var (billing, shipping) = (_customer.BillingAddressId, _customer.ShippingAddressId);

        var otherCustomerAddress = await GetOtherCustomerAddressAsync();
        await _genericAttributeService.SaveAttributeAsync(_customer, AvalaraTaxDefaults.ValidatedAddressIdAttribute, otherCustomerAddress.Id, storeId);
        await _controller.UseValidatedAddress(otherCustomerAddress.Id, true);
        await AssertNotLinkedAsync(otherCustomerAddress.Id, billing, shipping);

        var orderAddressId = GetOrderAddressId();
        await _genericAttributeService.SaveAttributeAsync(_customer, AvalaraTaxDefaults.ValidatedAddressIdAttribute, orderAddressId, storeId);
        await _controller.UseValidatedAddress(orderAddressId, true);
        await AssertNotLinkedAsync(orderAddressId, billing, shipping);
    }

    [Test]
    public async Task CanUseOnlyTheValidatedAddressCreatedForCustomer()
    {
        var storeId = await GetStoreIdAsync();
        var validatedAddress = new Address { FirstName = "Validated", Email = "validated@test.com", CreatedOnUtc = DateTime.UtcNow };
        await _addressService.InsertAddressAsync(validatedAddress);
        await _genericAttributeService.SaveAttributeAsync(_customer, AvalaraTaxDefaults.ValidatedAddressIdAttribute, validatedAddress.Id, storeId);

        //a different identifier is refused even when a validated address is pending
        var otherCustomerAddress = await GetOtherCustomerAddressAsync();
        var (billing, shipping) = (_customer.BillingAddressId, _customer.ShippingAddressId);
        await _controller.UseValidatedAddress(otherCustomerAddress.Id, true);
        await AssertNotLinkedAsync(otherCustomerAddress.Id, billing, shipping);

        //the pending identifier is single-use, so it was consumed by the previous attempt
        await _controller.UseValidatedAddress(validatedAddress.Id, true);
        (await _customerService.GetCustomerAddressAsync(_customer.Id, validatedAddress.Id)).Should().BeNull();

        await _genericAttributeService.SaveAttributeAsync(_customer, AvalaraTaxDefaults.ValidatedAddressIdAttribute, validatedAddress.Id, storeId);
        await _controller.UseValidatedAddress(validatedAddress.Id, true);

        (await _customerService.GetCustomerAddressAsync(_customer.Id, validatedAddress.Id)).Should().NotBeNull();
        (await _genericAttributeService.GetAttributeAsync<int>(_customer, AvalaraTaxDefaults.ValidatedAddressIdAttribute, storeId)).Should().Be(0);

        var customer = await _customerService.GetCustomerByIdAsync(_customer.Id);
        if (_taxSettings.TaxBasedOn == TaxBasedOn.BillingAddress)
            customer.BillingAddressId.Should().Be(validatedAddress.Id);

        //the customer's own address can still be selected
        await _controller.UseValidatedAddress(validatedAddress.Id, false);
        (await _customerService.GetCustomerAddressAsync(_customer.Id, validatedAddress.Id)).Should().NotBeNull();

        await _customerService.RemoveCustomerAddressAsync(customer, validatedAddress);
        customer.BillingAddressId = billing;
        customer.ShippingAddressId = shipping;
        await _customerService.UpdateCustomerAsync(customer);
        await _addressService.DeleteAddressAsync(validatedAddress);
    }
}
