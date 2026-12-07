using FluentAssertions;
using Nop.Core.Domain.Catalog;
using Nop.Services.Catalog;
using NUnit.Framework;

namespace Nop.Tests.Nop.Services.Tests.Catalog;

[TestFixture]
public class SpecificationAttributeServiceTests : ServiceTest
{
    private ISpecificationAttributeService _specificationAttributeService;

    [OneTimeSetUp]
    public void SetUp()
    {
        _specificationAttributeService = GetService<ISpecificationAttributeService>();
    }

    [Test]
    public async Task GetSpecificationAttributesAndGroupsShouldFilterBySearchName()
    {
        var token = Guid.NewGuid().ToString("N")[..8];
        var matchingGroup = new SpecificationAttributeGroup { Name = $"GroupAlpha-{token}" };
        var otherGroup = new SpecificationAttributeGroup { Name = $"GroupBeta-{token}" };
        await _specificationAttributeService.InsertSpecificationAttributeGroupAsync(matchingGroup);
        await _specificationAttributeService.InsertSpecificationAttributeGroupAsync(otherGroup);

        var matchingAttr = new SpecificationAttribute { Name = $"ScreenSize-{token}", SpecificationAttributeGroupId = matchingGroup.Id };
        var otherAttr = new SpecificationAttribute { Name = $"Weight-{token}", SpecificationAttributeGroupId = otherGroup.Id };
        await _specificationAttributeService.InsertSpecificationAttributeAsync(matchingAttr);
        await _specificationAttributeService.InsertSpecificationAttributeAsync(otherAttr);

        try
        {
            var filteredAttrs = await _specificationAttributeService.GetSpecificationAttributesByGroupIdAsync(matchingGroup.Id, $"ScreenSize-{token}");
            filteredAttrs.Select(a => a.Id).Should().ContainSingle().Which.Should().Be(matchingAttr.Id);

            var filteredGroups = await _specificationAttributeService.GetSpecificationAttributeGroupsAsync(searchName: $"ScreenSize-{token}");
            filteredGroups.Select(g => g.Id).Should().ContainSingle().Which.Should().Be(matchingGroup.Id);

            var noMatchAttrs = await _specificationAttributeService.GetSpecificationAttributesByGroupIdAsync(matchingGroup.Id, $"NonExistent-{token}");
            noMatchAttrs.Should().BeEmpty();
        }
        finally
        {
            await _specificationAttributeService.DeleteSpecificationAttributeAsync(matchingAttr);
            await _specificationAttributeService.DeleteSpecificationAttributeAsync(otherAttr);
            await _specificationAttributeService.DeleteSpecificationAttributeGroupAsync(matchingGroup);
            await _specificationAttributeService.DeleteSpecificationAttributeGroupAsync(otherGroup);
        }
    }
}
