using AppTrack.CORE.Services;
using AppTrack.DOMAIN;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AppTrack.Tests.Services
{
    public class AppServiceTests
    {
        private readonly Mock<IAppRepository> _appRepoMock;
        private readonly Mock<ICostCenterRepository> _costCenterRepoMock;
        private readonly Mock<IDatabaseRepository> _databaseRepoMock;
        private readonly AppService _appService;

        public AppServiceTests()
        {
            _appRepoMock = new Mock<IAppRepository>();
            _costCenterRepoMock = new Mock<ICostCenterRepository>();
            _databaseRepoMock = new Mock<IDatabaseRepository>();

            _appService = new AppService(
                _appRepoMock.Object,
                _costCenterRepoMock.Object,
                _databaseRepoMock.Object
            );
        }

        [Fact]
        public async Task UpsertAsync_ShouldThrow_WhenCostCenterInvalid()
        {
            var app = new App { IdCostCenter = 99, IdDatabase = 1 };

            _costCenterRepoMock.Setup(r => r.GetAll())
                .Returns(new List<CostCenter>().AsQueryable());

            _databaseRepoMock.Setup(r => r.GetAll())
                .Returns(new List<Database> { new Database { Id = 1 } }.AsQueryable());

            await Assert.ThrowsAsync<Exception>(() => _appService.UpsertAsync(app));
        }

        [Fact]
        public async Task UpsertAsync_ShouldThrow_WhenDatabaseInvalid()
        {
            var app = new App { IdCostCenter = 1, IdDatabase = 99 };

            _costCenterRepoMock.Setup(r => r.GetAll())
                .Returns(new List<CostCenter> { new CostCenter { Id = 1 } }.AsQueryable());

            _databaseRepoMock.Setup(r => r.GetAll())
                .Returns(new List<Database>().AsQueryable());

            await Assert.ThrowsAsync<Exception>(() => _appService.UpsertAsync(app));
        }

        [Fact]
        public async Task UpsertAsync_ShouldInsert_WhenNewApp()
        {
            var app = new App
            {
                Id = 0,
                Name = "NewApp",
                Code = "A01",
                IdCostCenter = 1,
                IdDatabase = 1,
                Status = 1,
                SupportEmail = new List<SupportEmail> { new SupportEmail { Email = "test@app.com" } }
            };

            _costCenterRepoMock.Setup(r => r.GetAll())
                .Returns(new List<CostCenter> { new CostCenter { Id = 1 } }.AsQueryable());

            _databaseRepoMock.Setup(r => r.GetAll())
                .Returns(new List<Database> { new Database { Id = 1 } }.AsQueryable());

            _appRepoMock.Setup(r => r.GetAll())
                .Returns(new List<App>().AsQueryable());

            _appRepoMock.Setup(r => r.Insert(It.IsAny<App>()))
                .ReturnsAsync((App a) => a);

            _appRepoMock.Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            var result = await _appService.UpsertAsync(app);

            Assert.NotNull(result);
            Assert.Equal("NewApp", result.Name);
            _appRepoMock.Verify(r => r.Insert(It.IsAny<App>()), Times.Once);
            _appRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldCallRepository()
        {
            var app = new App { Id = 10, Name = "AppToDelete" };

            _appRepoMock.Setup(r => r.Delete(10)).ReturnsAsync(app);
            _appRepoMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

            var result = await _appService.DeleteAsync(10);

            Assert.Equal("AppToDelete", result.Name);
            _appRepoMock.Verify(r => r.Delete(10), Times.Once);
            _appRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
    }
}
