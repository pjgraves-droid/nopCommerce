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
public class AdminCustomerModelFactoryTests : WebTest
{
    private ICustomerModelFactory _customerModelFactory;
    private ICustomerService _customerService;
    private IPermissionService _permissionService;

    [OneTimeSetUp]
    public void SetUp()
    {
        _customerModelFactory = GetService<ICustomerModelFactory>();
        _customerService = GetService<ICustomerService>();
        _permissionService = GetService<IPermissionService>();
    }

    [Test]
    public async Task PrepareCustomerModelShouldSetBlockPermissionsBasedOnMatchingPermissions()
    {
        var adminRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.AdministratorsRoleName);
        var allPermissions = await _permissionService.GetAllPermissionRecordsAsync();
        var ordersPerm = allPermissions.First(p => p.SystemName == StandardPermission.Orders.ORDERS_VIEW);
        var activityLogPerm = allPermissions.First(p => p.SystemName == StandardPermission.Customers.ACTIVITY_LOG_VIEW);
        var impersonatePerm = allPermissions.First(p => p.SystemName == StandardPermission.Customers.CUSTOMERS_IMPERSONATION);

        var modelWithPermissions = await _customerModelFactory.PrepareCustomerModelAsync(new(), null);
        modelWithPermissions.CanViewOrders.Should().BeTrue();
        modelWithPermissions.CanViewActivityLog.Should().BeTrue();
        modelWithPermissions.CanImpersonate.Should().BeTrue();

        var cacheManager = GetService<IStaticCacheManager>();
        var targetPermissions = new[] { ordersPerm, activityLogPerm, impersonatePerm };
        foreach (var perm in targetPermissions)
            await _permissionService.DeletePermissionRecordCustomerRoleMappingAsync(perm.Id, adminRole.Id);
        await cacheManager.ClearAsync();

        try
        {
            var modelWithoutPermissions = await _customerModelFactory.PrepareCustomerModelAsync(new(), null);
            modelWithoutPermissions.CanViewOrders.Should().BeFalse();
            modelWithoutPermissions.CanViewActivityLog.Should().BeFalse();
            modelWithoutPermissions.CanImpersonate.Should().BeFalse();
        }
        finally
        {
            foreach (var perm in targetPermissions)
            {
                await _permissionService.InsertPermissionRecordCustomerRoleMappingAsync(new PermissionRecordCustomerRoleMapping
                {
                    PermissionRecordId = perm.Id,
                    CustomerRoleId = adminRole.Id
                });
            }
            await cacheManager.ClearAsync();
        }
    }
}
