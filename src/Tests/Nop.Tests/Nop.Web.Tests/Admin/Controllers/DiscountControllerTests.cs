using AutoMapper;
using FluentAssertions;
using Moq;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Discounts;
using Nop.Core.Domain.Vendors;
using Nop.Core.Infrastructure.Mapper;
using Nop.Services.Catalog;
using Nop.Services.Discounts;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Areas.Admin.Controllers;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Areas.Admin.Infrastructure.Mapper;
using Nop.Web.Areas.Admin.Models.Discounts;
using NUnit.Framework;

namespace Nop.Tests.Nop.Web.Tests.Admin.Controllers;

[TestFixture]
public class DiscountControllerTests : BaseNopTest
{
    private const int VENDOR_ID = 1;
    private IDiscountService _discountService;
    private DiscountController _vendorController;

    [OneTimeSetUp]
    public void SetUp()
    {
        AutoMapperConfiguration.Init(new MapperConfiguration(cfg => cfg.AddProfile(typeof(AdminMapperConfiguration))));

        _discountService = GetService<IDiscountService>();

        var vendorWorkContext = new Mock<IWorkContext>();
        vendorWorkContext.Setup(w => w.GetCurrentVendorAsync()).ReturnsAsync(new Vendor { Id = VENDOR_ID });

        _vendorController = new DiscountController(GetService<CatalogSettings>(),
            GetService<ICategoryService>(),
            GetService<ICustomerActivityService>(),
            GetService<IDiscountModelFactory>(),
            GetService<IDiscountPluginManager>(),
            _discountService,
            GetService<ILocalizationService>(),
            GetService<IManufacturerService>(),
            GetService<INotificationService>(),
            GetService<IPermissionService>(),
            GetService<IProductService>(),
            vendorWorkContext.Object);
    }

    [Test]
    public async Task VendorCreateShouldForceAssignedToSkusAndOwnVendor()
    {
        var name = $"vendor-create-{Guid.NewGuid()}";
        var model = new DiscountModel
        {
            Name = name,
            DiscountTypeId = (int)DiscountType.AssignedToOrderTotal,
            UsePercentage = true,
            DiscountPercentage = 90,
            VendorId = null
        };

        await _vendorController.Create(model, false);

        var discount = (await _discountService.GetAllDiscountsAsync(discountName: name, showHidden: true, isActive: null)).Single();
        try
        {
            discount.DiscountType.Should().Be(DiscountType.AssignedToSkus);
            discount.VendorId.Should().Be(VENDOR_ID);
        }
        finally
        {
            await _discountService.DeleteDiscountAsync(discount);
        }
    }

    [Test]
    public async Task VendorEditShouldNotChangeDiscountTypeOrVendor()
    {
        var discount = new Discount
        {
            Name = $"vendor-edit-{Guid.NewGuid()}",
            DiscountType = DiscountType.AssignedToSkus,
            VendorId = VENDOR_ID,
            DiscountAmount = 1
        };
        await _discountService.InsertDiscountAsync(discount);

        try
        {
            var model = new DiscountModel
            {
                Id = discount.Id,
                Name = discount.Name,
                DiscountTypeId = (int)DiscountType.AssignedToOrderTotal,
                UsePercentage = true,
                DiscountPercentage = 90,
                VendorId = null
            };

            await _vendorController.Edit(model, false);

            var updated = await _discountService.GetDiscountByIdAsync(discount.Id);
            updated.DiscountType.Should().Be(DiscountType.AssignedToSkus);
            updated.VendorId.Should().Be(VENDOR_ID);
            updated.DiscountPercentage.Should().Be(90);
        }
        finally
        {
            await _discountService.DeleteDiscountAsync(discount);
        }
    }
}
