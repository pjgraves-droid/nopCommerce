using AutoMapper;
using FluentAssertions;
using Nop.Core.Caching;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Security;
using Nop.Core.Infrastructure.Mapper;
using Nop.Services.Customers;
using Nop.Services.Security;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Areas.Admin.Infrastructure.Mapper;
using NUnit.Framework;

namespace Nop.Tests.Nop.Web.Tests.Admin.Factories;

[TestFixture]
public class AdminProductModelFactoryTests : WebTest
{
    private ICustomerService _customerService;
    private IProductModelFactory _productModelFactory;
    private IPermissionService _permissionService;

    [OneTimeSetUp]
    public void SetUp()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile(typeof(AdminMapperConfiguration)));
        AutoMapperConfiguration.Init(config);

        _customerService = GetService<ICustomerService>();
        _productModelFactory = GetService<IProductModelFactory>();
        _permissionService = GetService<IPermissionService>();
    }

    [Test]
    public async Task PrepareProductModelShouldSetCanViewOrdersBasedOnPermission()
    {
        var adminRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.AdministratorsRoleName);
        var permission = (await _permissionService.GetAllPermissionRecordsAsync())
            .First(p => p.SystemName == StandardPermission.Orders.ORDERS_VIEW);

        var modelWithPermission = await _productModelFactory.PrepareProductModelAsync(new(), null);
        modelWithPermission.CanViewOrders.Should().BeTrue();

        var cacheManager = GetService<IStaticCacheManager>();
        await _permissionService.DeletePermissionRecordCustomerRoleMappingAsync(permission.Id, adminRole.Id);
        await cacheManager.ClearAsync();
        try
        {
            var modelWithoutPermission = await _productModelFactory.PrepareProductModelAsync(new(), null);
            modelWithoutPermission.CanViewOrders.Should().BeFalse();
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
