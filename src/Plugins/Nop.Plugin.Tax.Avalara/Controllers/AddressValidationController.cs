using LinqToDB;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Tax;
using Nop.Data;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.Tax.Avalara.Controllers;

[AutoValidateAntiforgeryToken]
public class AddressValidationController : BaseController
{
    #region Fields

    protected readonly IAddressService _addressService;
    protected readonly ICustomerService _customerService;
    protected readonly IGenericAttributeService _genericAttributeService;
    protected readonly IRepository<CustomerAddressMapping> _customerAddressMappingRepository;
    protected readonly IRepository<Order> _orderRepository;
    protected readonly IStoreContext _storeContext;
    protected readonly IWorkContext _workContext;
    protected readonly TaxSettings _taxSettings;

    #endregion

    #region Ctor

    public AddressValidationController(IAddressService addressService,
        ICustomerService customerService,
        IGenericAttributeService genericAttributeService,
        IRepository<CustomerAddressMapping> customerAddressMappingRepository,
        IRepository<Order> orderRepository,
        IStoreContext storeContext,
        IWorkContext workContext,
        TaxSettings taxSettings)
    {
        _addressService = addressService;
        _customerService = customerService;
        _genericAttributeService = genericAttributeService;
        _customerAddressMappingRepository = customerAddressMappingRepository;
        _orderRepository = orderRepository;
        _storeContext = storeContext;
        _workContext = workContext;
        _taxSettings = taxSettings;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Get the validated address created for the customer by the address validation
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="addressId">Address identifier passed by the client</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the address; null if the identifier doesn't match the one created for the customer
    /// </returns>
    protected virtual async Task<Address> GetValidatedAddressAsync(Customer customer, int addressId)
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var validatedAddressId = await _genericAttributeService
            .GetAttributeAsync<int>(customer, AvalaraTaxDefaults.ValidatedAddressIdAttribute, store.Id);

        //the stored identifier can be used only once
        if (validatedAddressId > 0)
            await _genericAttributeService.SaveAttributeAsync<int?>(customer, AvalaraTaxDefaults.ValidatedAddressIdAttribute, null, store.Id);

        if (validatedAddressId <= 0 || validatedAddressId != addressId)
            return null;

        //ensure the address isn't already used by any customer or order
        if (await _customerAddressMappingRepository.Table.AnyAsync(mapping => mapping.AddressId == addressId))
            return null;

        if (await _orderRepository.Table.AnyAsync(order => order.BillingAddressId == addressId ||
            order.ShippingAddressId == addressId || order.PickupAddressId == addressId))
        {
            return null;
        }

        return await _addressService.GetAddressByIdAsync(addressId);
    }

    #endregion

    #region Methods

    [HttpPost]
    public async Task<IActionResult> UseValidatedAddress(int addressId, bool isNewAddress)
    {
        var customer = await _workContext.GetCurrentCustomerAsync();

        //try to get an address by the passed identifier, only the customer's own or the one just validated for them
        var address = isNewAddress
            ? await GetValidatedAddressAsync(customer, addressId)
            : await _customerService.GetCustomerAddressAsync(customer.Id, addressId);
        if (address != null)
        {
            //add address to customer collection if it's a new
            if (isNewAddress)
                await _customerService.InsertCustomerAddressAsync(customer, address);

            //and update appropriate customer address
            if (_taxSettings.TaxBasedOn == TaxBasedOn.BillingAddress)
                customer.BillingAddressId = address.Id;
            if (_taxSettings.TaxBasedOn == TaxBasedOn.ShippingAddress)
                customer.ShippingAddressId = address.Id;
            await _customerService.UpdateCustomerAsync(customer);
        }

        //nothing to return
        return Content(string.Empty);
    }

    #endregion
}
