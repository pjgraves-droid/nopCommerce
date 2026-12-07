using FluentAssertions;
using Nop.Core.Domain.Catalog;
using Nop.Services.Catalog;
using NUnit.Framework;

namespace Nop.Tests.Nop.Services.Tests.Catalog;

[TestFixture]
public class ProductTagServiceTests : ServiceTest
{
    private IProductService _productService;
    private IProductTagService _productTagService;

    [OneTimeSetUp]
    public void SetUp()
    {
        _productService = GetService<IProductService>();
        _productTagService = GetService<IProductTagService>();
    }

    [Test]
    public async Task GetProductCountShouldMatchSearchProductsWhenShowHiddenIsTrue()
    {
        var tagName = $"repro-tag-{Guid.NewGuid():N}";
        var activeProduct = new Product { Name = "Active Tagged Product", Published = true };
        var deletedProduct = new Product { Name = "Deleted Tagged Product", Published = true };
        await _productService.InsertProductAsync(activeProduct);
        await _productService.InsertProductAsync(deletedProduct);

        ProductTag tag = null;
        try
        {
            await _productTagService.UpdateProductTagsAsync(activeProduct, [tagName]);
            await _productTagService.UpdateProductTagsAsync(deletedProduct, [tagName]);

            tag = (await _productTagService.GetAllProductTagsAsync(tagName)).First();

            await _productService.DeleteProductAsync(deletedProduct);

            var countByTag = await _productTagService.GetProductCountByProductTagIdAsync(tag.Id, storeId: 0, showHidden: true);
            var searchResults = await _productService.SearchProductsAsync(productTagId: tag.Id, showHidden: true);

            countByTag.Should().Be(searchResults.TotalCount);
            countByTag.Should().Be(1);
        }
        finally
        {
            if (tag != null)
                await _productTagService.DeleteProductTagAsync(tag);
            await _productService.DeleteProductAsync(activeProduct);
        }
    }
}
