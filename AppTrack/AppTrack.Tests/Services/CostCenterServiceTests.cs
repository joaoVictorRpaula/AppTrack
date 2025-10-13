using AppTrack.CORE.Services;
using AppTrack.DOMAIN;
using AppTrack.INFRA.Repositories;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AppTrack.Tests.Services
{
    public class CostCenterServiceTests
    {
        private readonly Mock<ICostCenterRepository> _repositoryMock;
        private readonly CostCenterService _service;

        public CostCenterServiceTests()
        {
            _repositoryMock = new Mock<ICostCenterRepository>();
            _service = new CostCenterService(_repositoryMock.Object);
        }

        [Fact]
        public void GetAll_ShouldReturnAllCostCenters()
        {
            var costCenters = new List<CostCenter>
            {
                new CostCenter { Id = 1, CostCenterCode = "CC01" },
                new CostCenter { Id = 2, CostCenterCode = "CC02" }
            }.AsQueryable();

            _repositoryMock.Setup(r => r.GetAll()).Returns(costCenters);

            var result = _service.GetAll();

            Assert.Equal(2, result.Count());
            Assert.Contains(result, x => x.CostCenterCode == "CC01");
        }

        [Fact]
        public void GetById_ShouldReturnCorrectCostCenter()
        {
            var costCenter = new CostCenter { Id = 1, CostCenterCode = "CC01" };
            _repositoryMock.Setup(r => r.GetById(1)).Returns(costCenter);

            var result = _service.GetById(1);

            Assert.NotNull(result);
            Assert.Equal("CC01", result.CostCenterCode);
        }

        [Fact]
        public async Task InsertAsync_ShouldInsertAndSaveChanges()
        {
            var costCenter = new CostCenter { Id = 1, CostCenterCode = "CC01" };
            _repositoryMock.Setup(r => r.Insert(costCenter)).ReturnsAsync(costCenter);

            var result = await _service.InsertAsync(costCenter);

            Assert.Equal(costCenter, result);
            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateAndSaveChanges()
        {
            var costCenter = new CostCenter { Id = 1, CostCenterCode = "CC01" };
            _repositoryMock.Setup(r => r.Update(costCenter)).Returns(costCenter);

            var result = await _service.UpdateAsync(costCenter);

            Assert.Equal(costCenter, result);
            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDelete_WhenNoAppLinked()
        {
            var costCenter = new CostCenter
            {
                Id = 1,
                CostCenterCode = "CC01",
                App = new List<App>()
            };

            var allCostCenters = new List<CostCenter> { costCenter }.AsQueryable();

            _repositoryMock.Setup(r => r.GetAll()).Returns(allCostCenters);
            _repositoryMock.Setup(r => r.Delete(1)).ReturnsAsync(costCenter);

            var result = await _service.DeleteAsync(1);

            Assert.Equal(costCenter, result);
            _repositoryMock.Verify(r => r.Delete(1), Times.Once);
            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowException_WhenCostCenterNotFound()
        {
            var allCostCenters = new List<CostCenter>().AsQueryable();
            _repositoryMock.Setup(r => r.GetAll()).Returns(allCostCenters);

            var ex = await Assert.ThrowsAsync<Exception>(() => _service.DeleteAsync(999));

            Assert.Equal("There is no Cost Center with Id 999", ex.Message);
            _repositoryMock.Verify(r => r.Delete(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowException_WhenCostCenterHasLinkedApps()
        {
            var costCenter = new CostCenter
            {
                Id = 1,
                CostCenterCode = "CC01",
                App = new List<App> { new App { Id = 10, Name = "APP001" } }
            };

            var allCostCenters = new List<CostCenter> { costCenter }.AsQueryable();
            _repositoryMock.Setup(r => r.GetAll()).Returns(allCostCenters);

            var ex = await Assert.ThrowsAsync<Exception>(() => _service.DeleteAsync(1));

            Assert.Equal($"The cost center '{costCenter.CostCenterCode}' is currently linked to one or more applications. Please remove the associations before deleting it.", ex.Message);
            _repositoryMock.Verify(r => r.Delete(It.IsAny<int>()), Times.Never);
        }
    }
}
