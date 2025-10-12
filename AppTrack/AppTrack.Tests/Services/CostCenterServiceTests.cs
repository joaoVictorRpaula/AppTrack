using AppTrack.CORE.Services;
using AppTrack.DOMAIN;
using AppTrack.INFRA.Repositories;
using Moq;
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
            _repositoryMock.Setup(r => r.Update(costCenter)).ReturnsAsync(costCenter);

            var result = await _service.UpdateAsync(costCenter);

            Assert.Equal(costCenter, result);
            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteAndSaveChanges()
        {
            var costCenter = new CostCenter { Id = 1, CostCenterCode = "CC01" };
            _repositoryMock.Setup(r => r.Delete(1)).ReturnsAsync(costCenter);

            var result = await _service.DeleteAsync(1);

            Assert.Equal(costCenter, result);
            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnNull_WhenNotFound()
        {
            _repositoryMock.Setup(r => r.Delete(99)).ReturnsAsync((CostCenter?)null);

            var result = await _service.DeleteAsync(99);

            Assert.Null(result);
            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
    }
}
