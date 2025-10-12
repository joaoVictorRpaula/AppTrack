using AppTrack.API.Controllers;
using AppTrack.CORE.Services;
using AppTrack.DOMAIN;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AppTrack.Tests.Controllers
{
    public class CostCenterControllerTests
    {
        private readonly Mock<ICostCenterService> _costCenterServiceMock;
        private readonly CostCenterController _controller;

        public CostCenterControllerTests()
        {
            _costCenterServiceMock = new Mock<ICostCenterService>();
            _controller = new CostCenterController(_costCenterServiceMock.Object);
        }

        [Fact]
        public void Get_ShouldReturnQueryableOfCostCenters()
        {
            var costCenters = new List<CostCenter>
            {
                new CostCenter { Id = 1, CostCenterCode = "CostCenter 1" },
                new CostCenter { Id = 2, CostCenterCode = "CostCenter 2" }
            }.AsQueryable();

            _costCenterServiceMock.Setup(s => s.GetAll()).Returns(costCenters);

            var result = _controller.Get();

            Assert.Equal(2, result.Count());
            Assert.Equal("CostCenter 1", result.First().CostCenterCode);
        }

        [Fact]
        public async Task Post_ShouldReturnOk_WithCreatedCostCenter()
        {
            var newCostCenter = new CostCenter { Id = 1, CostCenterCode = "Created CostCenter" };

            _costCenterServiceMock.Setup(s => s.InsertAsync(It.IsAny<CostCenter>()))
                .ReturnsAsync(newCostCenter);

            var result = await _controller.Post(new CostCenter { CostCenterCode = "Test CostCenter" });

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedCostCenter = Assert.IsType<CostCenter>(okResult.Value);
            Assert.Equal("Created CostCenter", returnedCostCenter.CostCenterCode);
        }

        [Fact]
        public async Task Delete_ShouldReturnOk_WhenSuccessful()
        {
            var deletedCostCenter = new CostCenter { Id = 10, CostCenterCode = "CostCenter Deleted" };

            _costCenterServiceMock.Setup(s => s.DeleteAsync(10))
                .ReturnsAsync(deletedCostCenter);

            var result = await _controller.Delete(10);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedCostCenter = Assert.IsType<CostCenter>(okResult.Value);
            Assert.Equal("CostCenter Deleted", returnedCostCenter.CostCenterCode);
        }

        [Fact]
        public async Task Delete_ShouldReturnBadRequest_WhenExceptionThrown()
        {
            _costCenterServiceMock.Setup(s => s.DeleteAsync(99))
                .ThrowsAsync(new Exception("Cannot delete"));

            var result = await _controller.Delete(99);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);

            var value = badRequest.Value!;
            var messageProp = value.GetType().GetProperty("message")!;
            var message = (string)messageProp.GetValue(value)!;

            Assert.Equal("Cannot delete", message);
        }


        [Fact]
        public void GetById_ShouldReturnOk_WhenFound()
        {
            var costCenter = new CostCenter { Id = 5, CostCenterCode = "Found CostCenter" };

            _costCenterServiceMock.Setup(s => s.GetById(5))
                .Returns(costCenter);

            var result = _controller.GetById(5);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedCostCenter = Assert.IsType<CostCenter>(okResult.Value);
            Assert.Equal("Found CostCenter", returnedCostCenter.CostCenterCode);
        }

        [Fact]
        public void GetById_ShouldReturnNotFound_WhenNull()
        {
            _costCenterServiceMock.Setup(s => s.GetById(100)).Returns((CostCenter)null!);

            var result = _controller.GetById(100);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
