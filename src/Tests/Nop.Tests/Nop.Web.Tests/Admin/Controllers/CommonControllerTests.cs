using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using Moq;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Services.Seo;
using Nop.Web.Areas.Admin.Controllers;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Areas.Admin.Models.Common;
using NUnit.Framework;

namespace Nop.Tests.Nop.Web.Tests.Admin.Controllers;

[TestFixture]
public class CommonControllerTests
{
    private const string BACKUP_DIRECTORY = "/app/wwwroot/db_backups";
    private const string EXISTING_BACKUP = "database_2024-01-01-00-00-00_1234567890.bak";

    private Mock<INopDataProvider> _dataProvider;
    private Mock<INopFileProvider> _fileProvider;
    private Mock<INotificationService> _notificationService;
    private CommonController _controller;

    [SetUp]
    public void SetUp()
    {
        _dataProvider = new Mock<INopDataProvider>();
        _fileProvider = new Mock<INopFileProvider>();
        _fileProvider.Setup(p => p.GetFileName(It.IsAny<string>())).Returns<string>(Path.GetFileName);
        _notificationService = new Mock<INotificationService>();

        var maintenanceService = new Mock<IMaintenanceService>();
        maintenanceService.Setup(s => s.GetAllBackupFiles())
            .Returns(new List<string> { $"{BACKUP_DIRECTORY}/{EXISTING_BACKUP}" });

        var commonModelFactory = new Mock<ICommonModelFactory>();
        commonModelFactory.Setup(f => f.PrepareMaintenanceModelAsync(It.IsAny<MaintenanceModel>()))
            .ReturnsAsync((MaintenanceModel model) => model);

        _controller = new CommonController(commonModelFactory.Object,
            Mock.Of<ICustomerService>(),
            _dataProvider.Object,
            Mock.Of<IDateTimeHelper>(),
            Mock.Of<ILanguageService>(),
            Mock.Of<ILocalizationService>(),
            maintenanceService.Object,
            _fileProvider.Object,
            _notificationService.Object,
            Mock.Of<IPermissionService>(),
            Mock.Of<IQueuedEmailService>(),
            Mock.Of<IShoppingCartService>(),
            Mock.Of<IStaticCacheManager>(),
            Mock.Of<IUrlRecordService>(),
            Mock.Of<IWebHelper>(),
            Mock.Of<IWorkContext>());
    }

    private void SetForm(string action, string backupFileName)
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.ContentType = "application/x-www-form-urlencoded";
        httpContext.Request.Form = new FormCollection(new Dictionary<string, StringValues>
        {
            ["action"] = action,
            ["backupFileName"] = backupFileName
        });
        _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
    }

    [TestCase("x'; DROP TABLE [Customer]; --")]
    [TestCase("x' WITH REPLACE; EXEC sp_configure 'show advanced options', 1; --.bak")]
    [TestCase("missing.bak")]
    public async Task RestoreBackupShouldRejectFileNameNotInBackupList(string backupFileName)
    {
        SetForm("restore-backup", backupFileName);

        var result = await _controller.BackupAction(new MaintenanceModel());

        result.Should().BeOfType<ViewResult>();
        _dataProvider.Verify(p => p.RestoreDatabaseAsync(It.IsAny<string>()), Times.Never);
        _notificationService.Verify(s => s.ErrorNotificationAsync(It.IsAny<Exception>(), It.IsAny<bool>()), Times.Once);
    }

    [TestCase("x'.bak")]
    [TestCase("../../appsettings.json")]
    public async Task DeleteBackupShouldRejectFileNameNotInBackupList(string backupFileName)
    {
        SetForm("delete-backup", backupFileName);

        await _controller.BackupAction(new MaintenanceModel());

        _fileProvider.Verify(p => p.DeleteFile(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task RestoreBackupShouldUseMatchingBackupFile()
    {
        SetForm("restore-backup", EXISTING_BACKUP);

        await _controller.BackupAction(new MaintenanceModel());

        _dataProvider.Verify(p => p.RestoreDatabaseAsync($"{BACKUP_DIRECTORY}/{EXISTING_BACKUP}"), Times.Once);
    }
}
