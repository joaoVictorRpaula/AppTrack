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
    public class AppControllerTests
    {
        private readonly Mock<IAppService> _appServiceMock;
        private readonly AppController _controller;

        public AppControllerTests()
        {
            _appServiceMock = new Mock<IAppService>();
            _controller = new AppController(_appServiceMock.Object);
        }

        [Fact]
        public void Get_ShouldReturnQueryableOfApps()
        {
            var apps = new List<App>
            {
                new App { Id = 1, Name = "App 1" },
                new App { Id = 2, Name = "App 2" }
            }.AsQueryable();

            _appServiceMock.Setup(s => s.GetAll()).Returns(apps);

            var result = _controller.Get();

            Assert.Equal(2, result.Count());
            Assert.Equal("App 1", result.First().Name);
        }

        [Fact]
        public async Task Post_ShouldReturnOk_WithCreatedApp()
        {
            var newApp = new App { Id = 1, Name = "Created App" };

            _appServiceMock.Setup(s => s.UpsertAsync(It.IsAny<App>()))
                .ReturnsAsync(newApp);

            var result = await _controller.Post(new App { Name = "Test App" });

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedApp = Assert.IsType<App>(okResult.Value);
            Assert.Equal("Created App", returnedApp.Name);
        }

        [Fact]
        public async Task Delete_ShouldReturnOk_WhenSuccessful()
        {
            var deletedApp = new App { Id = 10, Name = "App Deleted" };

            _appServiceMock.Setup(s => s.DeleteAsync(10))
                .ReturnsAsync(deletedApp);

            var result = await _controller.Delete(10);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedApp = Assert.IsType<App>(okResult.Value);
            Assert.Equal("App Deleted", returnedApp.Name);
        }

        [Fact]
        public async Task Delete_ShouldReturnBadRequest_WhenExceptionThrown()
        {
            _appServiceMock.Setup(s => s.DeleteAsync(99))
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
            var app = new App { Id = 5, Name = "Found App" };

            _appServiceMock.Setup(s => s.GetById(5))
                .Returns(app);

            var result = _controller.GetById(5);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedApp = Assert.IsType<App>(okResult.Value);
            Assert.Equal("Found App", returnedApp.Name);
        }

        [Fact]
        public void GetById_ShouldReturnNotFound_WhenNull()
        {
            _appServiceMock.Setup(s => s.GetById(100)).Returns((App)null!);

            var result = _controller.GetById(100);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
