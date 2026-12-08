using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using Nop.Core;
using Nop.Core.Infrastructure;
using Nop.Services.Media.RoxyFileman;
using NUnit.Framework;

namespace Nop.Tests.Nop.Services.Tests.Media;

[TestFixture]
public class RoxyFilemanServiceTests : BaseNopTest
{
    private Mock<IRoxyFilemanFileProvider> _fileProvider;
    private RoxyFilemanService _roxyFilemanService;
    private RoxyFilemanConfig _originalConfig;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _originalConfig = Singleton<RoxyFilemanConfig>.Instance;
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        Singleton<RoxyFilemanConfig>.Instance = _originalConfig;
    }

    [SetUp]
    public void SetUp()
    {
        Singleton<RoxyFilemanConfig>.Instance = new RoxyFilemanConfig
        {
            LANG = "en",
            FORBIDDEN_UPLOADS = string.Join(" ", NopRoxyFilemanDefaults.ForbiddenUploadExtensions),
            ALLOWED_UPLOADS = string.Empty
        };

        _fileProvider = new Mock<IRoxyFilemanFileProvider>();
        _roxyFilemanService = new RoxyFilemanService(_fileProvider.Object, new Mock<IWorkContext>().Object);
    }

    private static IFormFile CreateFormFile(string fileName)
    {
        var formFile = new Mock<IFormFile>();
        formFile.Setup(f => f.FileName).Returns(fileName);
        formFile.Setup(f => f.ContentType).Returns("application/octet-stream");
        formFile.Setup(f => f.OpenReadStream()).Returns(() => new MemoryStream([1, 2, 3]));
        return formFile.Object;
    }

    [TestCase("a.html")]
    [TestCase("a.HTM")]
    [TestCase("a.svg")]
    [TestCase("a.xml")]
    [TestCase("a.cshtml")]
    [TestCase("a.aspx")]
    [TestCase("a.js")]
    [TestCase("a.html.")]
    [TestCase("a.html ")]
    [TestCase("a.html::$DATA")]
    [TestCase("a.jpg.")]
    public async Task UploadFilesShouldRejectForbiddenExtensions(string fileName)
    {
        var act = () => _roxyFilemanService.UploadFilesAsync("/images/uploaded", [CreateFormFile("ok.jpg"), CreateFormFile(fileName)]);

        await act.Should().ThrowAsync<RoxyFilemanException>();
        _fileProvider.Verify(p => p.SaveFileAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Stream>()), Times.Never);
    }

    [Test]
    public async Task UploadFilesShouldSaveAllowedFiles()
    {
        await _roxyFilemanService.UploadFilesAsync("/images/uploaded", [CreateFormFile("a.jpg"), CreateFormFile("b.pdf")]);

        _fileProvider.Verify(p => p.SaveFileAsync("/images/uploaded", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Stream>()), Times.Exactly(2));
    }

    [Test]
    public async Task UploadFilesShouldApplyBuiltInListWhenConfigurationIsOutdated()
    {
        Singleton<RoxyFilemanConfig>.Instance.FORBIDDEN_UPLOADS = "zip js";

        var act = () => _roxyFilemanService.UploadFilesAsync("/images/uploaded", [CreateFormFile("a.html")]);

        await act.Should().ThrowAsync<RoxyFilemanException>();
    }

    [Test]
    public async Task UploadFilesShouldRespectAllowList()
    {
        Singleton<RoxyFilemanConfig>.Instance.ALLOWED_UPLOADS = "jpg png";

        var act = () => _roxyFilemanService.UploadFilesAsync("/images/uploaded", [CreateFormFile("a.pdf")]);
        await act.Should().ThrowAsync<RoxyFilemanException>();

        await _roxyFilemanService.UploadFilesAsync("/images/uploaded", [CreateFormFile("a.png")]);
        _fileProvider.Verify(p => p.SaveFileAsync(It.IsAny<string>(), "a.png", It.IsAny<string>(), It.IsAny<Stream>()), Times.Once);
    }

    [Test]
    public void FileOperationsShouldFailClosedWhenConfigurationIsNotLoaded()
    {
        Singleton<RoxyFilemanConfig>.Instance = null;

        var act = () => _roxyFilemanService.RenameFile("/images/uploaded/a.jpg", "a.txt");

        act.Should().Throw<RoxyFilemanException>();
        _fileProvider.Verify(p => p.RenameFile(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void FileOperationsShouldFailClosedWhenBothListsAreBlank()
    {
        Singleton<RoxyFilemanConfig>.Instance.FORBIDDEN_UPLOADS = string.Empty;
        Singleton<RoxyFilemanConfig>.Instance.ALLOWED_UPLOADS = string.Empty;

        var act = () => _roxyFilemanService.MoveFile("/images/uploaded/a.dat", "/images/uploaded/a.txt");

        act.Should().Throw<RoxyFilemanException>();
        _fileProvider.Verify(p => p.FileMove(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void RenameFileShouldRejectForbiddenDestination()
    {
        var act = () => _roxyFilemanService.RenameFile("/images/uploaded/a.jpg", "a.js");

        act.Should().Throw<RoxyFilemanException>();
        _fileProvider.Verify(p => p.RenameFile(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void RenameFileShouldAllowPermittedDestination()
    {
        _roxyFilemanService.RenameFile("/images/uploaded/a.jpg", "b.png");

        _fileProvider.Verify(p => p.RenameFile("/images/uploaded/a.jpg", "b.png"), Times.Once);
    }

    [Test]
    public void MoveFileShouldRejectForbiddenDestination()
    {
        var act = () => _roxyFilemanService.MoveFile("/images/uploaded/a.jpg", "/images/uploaded/a.svg");

        act.Should().Throw<RoxyFilemanException>();
        _fileProvider.Verify(p => p.FileMove(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void MoveFileShouldAllowPermittedDestination()
    {
        _roxyFilemanService.MoveFile("/images/uploaded/a.jpg", "/images/uploaded/sub/a.jpg");

        _fileProvider.Verify(p => p.FileMove("/images/uploaded/a.jpg", "/images/uploaded/sub/a.jpg"), Times.Once);
    }

    [Test]
    public void CopyFileShouldRejectForbiddenFile()
    {
        var act = () => _roxyFilemanService.CopyFile("/images/uploaded/a.html", "/images/uploaded/sub");

        act.Should().Throw<RoxyFilemanException>();
        _fileProvider.Verify(p => p.CopyFile(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void CopyFileShouldAllowPermittedFile()
    {
        _roxyFilemanService.CopyFile("/images/uploaded/a.jpg", "/images/uploaded/sub");

        _fileProvider.Verify(p => p.CopyFile("/images/uploaded/a.jpg", "/images/uploaded/sub"), Times.Once);
    }
}
