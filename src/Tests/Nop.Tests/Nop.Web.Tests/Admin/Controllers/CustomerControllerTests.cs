using ClosedXML.Excel;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Vendors;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.ExportImport;
using Nop.Web.Areas.Admin.Controllers;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Areas.Admin.Models.Customers;
using NUnit.Framework;

namespace Nop.Tests.Nop.Web.Tests.Admin.Controllers;

[TestFixture]
public class CustomerControllerTests : WebTest
{
    private const string ADMIN_EMAIL = "protected.admin@nopCommerce.com";
    private const string ATTACKER_EMAIL = "attacker@nopCommerce.com";
    private const string MFA_PROVIDER = "Some.MFA.Provider";

    private ICustomerService _customerService;
    private IGenericAttributeService _genericAttributeService;
    private Customer _adminCustomer;
    private Customer _nonAdminStaff;

    [OneTimeSetUp]
    public async Task SetUp()
    {
        _customerService = GetService<ICustomerService>();
        _genericAttributeService = GetService<IGenericAttributeService>();

        _adminCustomer = await CreateCustomerAsync(ADMIN_EMAIL,
            NopCustomerDefaults.RegisteredRoleName, NopCustomerDefaults.AdministratorsRoleName);
        _nonAdminStaff = await CreateCustomerAsync("support.staff@nopCommerce.com",
            NopCustomerDefaults.RegisteredRoleName);
    }

    [OneTimeTearDown]
    public async Task TearDown()
    {
        await _customerService.DeleteCustomerAsync(_adminCustomer);
        await _customerService.DeleteCustomerAsync(_nonAdminStaff);
    }

    private async Task<Customer> CreateCustomerAsync(string email, params string[] roleSystemNames)
    {
        var customer = new Customer
        {
            CustomerGuid = Guid.NewGuid(),
            Email = email,
            Username = email,
            Active = true,
            CreatedOnUtc = DateTime.UtcNow,
            LastActivityDateUtc = DateTime.UtcNow
        };
        await _customerService.InsertCustomerAsync(customer);

        foreach (var systemName in roleSystemNames)
        {
            var role = await _customerService.GetCustomerRoleBySystemNameAsync(systemName);
            await _customerService.AddCustomerRoleMappingAsync(new CustomerCustomerRoleMapping { CustomerId = customer.Id, CustomerRoleId = role.Id });
        }

        return customer;
    }

    private static IWorkContext GetWorkContextFor(Customer currentCustomer)
    {
        var workContext = new Mock<IWorkContext>();
        workContext.Setup(w => w.GetCurrentCustomerAsync()).ReturnsAsync(currentCustomer);
        workContext.Setup(w => w.GetCurrentVendorAsync()).ReturnsAsync((Vendor)null);

        return workContext.Object;
    }

    private static CustomerController GetController(Customer currentCustomer)
    {
        return ActivatorUtilities.CreateInstance<CustomerController>(GetService<IServiceProvider>(),
            GetWorkContextFor(currentCustomer), new Mock<ICustomerModelFactory>().Object);
    }

    private static ImportManager GetImportManager(Customer currentCustomer)
    {
        return ActivatorUtilities.CreateInstance<ImportManager>(GetService<IServiceProvider>(), GetWorkContextFor(currentCustomer));
    }

    [Test]
    public async Task NonAdminCannotChangeAdministratorEmailOrUsername()
    {
        var model = new CustomerModel
        {
            Id = _adminCustomer.Id,
            Email = ATTACKER_EMAIL,
            Username = ATTACKER_EMAIL,
            Active = true,
            SelectedCustomerRoleIds = (await _customerService.GetCustomerRoleIdsAsync(_adminCustomer)).ToList()
        };

        var result = await GetController(_nonAdminStaff).Edit(model, false, new FormCollection([]));

        result.Should().BeOfType<RedirectToActionResult>().Which.ActionName.Should().Be("Edit");
        var customer = await _customerService.GetCustomerByIdAsync(_adminCustomer.Id);
        customer.Email.Should().Be(ADMIN_EMAIL);
        customer.Username.Should().Be(ADMIN_EMAIL);
        (await _customerService.GetCustomerByEmailAsync(ATTACKER_EMAIL)).Should().BeNull();
    }

    [Test]
    public async Task NonAdminCannotRemoveAdministratorMfa()
    {
        await _genericAttributeService.SaveAttributeAsync(_adminCustomer, NopCustomerDefaults.SelectedMultiFactorAuthenticationProviderAttribute, MFA_PROVIDER);

        var result = await GetController(_nonAdminStaff).RemoveBindMFA(_adminCustomer.Id);

        result.Should().BeOfType<RedirectToActionResult>().Which.ActionName.Should().Be("Edit");
        var provider = await _genericAttributeService.GetAttributeAsync<string>(_adminCustomer, NopCustomerDefaults.SelectedMultiFactorAuthenticationProviderAttribute);
        provider.Should().Be(MFA_PROVIDER);
    }

    [Test]
    public async Task AdminCanRemoveAdministratorMfa()
    {
        var currentAdmin = await _customerService.GetCustomerByEmailAsync(NopTestsDefaults.AdminEmail);
        await _genericAttributeService.SaveAttributeAsync(_adminCustomer, NopCustomerDefaults.SelectedMultiFactorAuthenticationProviderAttribute, MFA_PROVIDER);

        await GetController(currentAdmin).RemoveBindMFA(_adminCustomer.Id);

        var provider = await _genericAttributeService.GetAttributeAsync<string>(_adminCustomer, NopCustomerDefaults.SelectedMultiFactorAuthenticationProviderAttribute);
        provider.Should().BeNullOrEmpty();
    }

    [Test]
    public async Task NonAdminCannotOverwriteAdministratorThroughImport()
    {
        var exported = await GetService<IExportManager>().ExportCustomersToXlsxAsync([_adminCustomer]);

        var import = async () =>
        {
            using var stream = new MemoryStream(exported);
            await GetImportManager(_nonAdminStaff).ImportCustomersFromXlsxAsync(stream);
        };

        await import.Should().ThrowAsync<NopException>();
        (await _customerService.GetCustomerByIdAsync(_adminCustomer.Id)).Email.Should().Be(ADMIN_EMAIL);
    }

    [Test]
    public async Task NonAdminCannotGrantAdministratorRoleThroughImport()
    {
        const string newEmail = "imported.admin@nopCommerce.com";
        var exported = await GetService<IExportManager>().ExportCustomersToXlsxAsync([_adminCustomer]);

        //turn the exported administrator row into a new customer that keeps the "Administrators" role
        using var source = new MemoryStream(exported);
        using var workbook = new XLWorkbook(source);
        var worksheet = workbook.Worksheet(1);
        foreach (var cell in worksheet.Row(1).CellsUsed())
        {
            if (cell.GetString() == "CustomerGuid")
                worksheet.Cell(2, cell.Address.ColumnNumber).Value = Guid.NewGuid().ToString();
            if (cell.GetString() == "Email" || cell.GetString() == "Username")
                worksheet.Cell(2, cell.Address.ColumnNumber).Value = newEmail;
        }
        using var modified = new MemoryStream();
        workbook.SaveAs(modified);
        modified.Position = 0;

        await GetImportManager(_nonAdminStaff).ImportCustomersFromXlsxAsync(modified);

        var imported = await _customerService.GetCustomerByEmailAsync(newEmail);
        imported.Should().NotBeNull();
        (await _customerService.IsAdminAsync(imported)).Should().BeFalse();
        await _customerService.DeleteCustomerAsync(imported);
    }
}
