using FluentAssertions;
using Nop.Core.Caching;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Security;
using Nop.Services.Customers;
using Nop.Services.Security;
using Nop.Web.Areas.Admin.Factories;
using NUnit.Framework;

namespace Nop.Tests.Nop.Web.Tests.Admin.Factories;

[TestFixture]
public class OrderModelFactoryTests : WebTest
{
    private ICustomerService _customerService;
    private IOrderModelFactory _orderModelFactory;
    private IPermissionService _permissionService;

    [OneTimeSetUp]
    public void SetUp()
    {
        _customerService = GetService<ICustomerService>();
        _orderModelFactory = GetService<IOrderModelFactory>();
        _permissionService = GetService<IPermissionService>();
    }

    [Test]
    public async Task PrepareOrderModelShouldSetCanViewShipmentsBasedOnPermission()
    {
        var adminRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.AdministratorsRoleName);
        var permission = (await _permissionService.GetAllPermissionRecordsAsync())
            .First(p => p.SystemName == StandardPermission.Orders.SHIPMENTS_VIEW);

        var modelWithPermission = await _orderModelFactory.PrepareOrderModelAsync(new(), null);
        modelWithPermission.CanViewShipments.Should().BeTrue();

        var cacheManager = GetService<IStaticCacheManager>();
        await _permissionService.DeletePermissionRecordCustomerRoleMappingAsync(permission.Id, adminRole.Id);
        await cacheManager.ClearAsync();
        try
        {
            var modelWithoutPermission = await _orderModelFactory.PrepareOrderModelAsync(new(), null);
            modelWithoutPermission.CanViewShipments.Should().BeFalse();
        }
        finally
        {
            await _permissionService.InsertPermissionRecordCustomerRoleMappingAsync(new PermissionRecordCustomerRoleMapping
            {
                PermissionRecordId = permission.Id,
                CustomerRoleId = adminRole.Id
            });
            await cacheManager.ClearAsync();
        }
    }
}
