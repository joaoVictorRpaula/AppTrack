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
    public class DatabaseControllerTests
    {
        private readonly Mock<IDatabaseService> _databaseServiceMock;
        private readonly DatabaseController _controller;

        public DatabaseControllerTests()
        {
            _databaseServiceMock = new Mock<IDatabaseService>();
            _controller = new DatabaseController(_databaseServiceMock.Object);
        }

        [Fact]
        public void Get_ShouldReturnQueryableOfDatabases()
        {
            var databases = new List<Database>
            {
                new Database { Id = 1, DatabaseName = "Database 1" },
                new Database { Id = 2, DatabaseName = "Database 2" }
            }.AsQueryable();

            _databaseServiceMock.Setup(s => s.GetAll()).Returns(databases);

            var result = _controller.Get();

            Assert.Equal(2, result.Count());
            Assert.Equal("Database 1", result.First().DatabaseName);
        }

        [Fact]
        public async Task Post_ShouldReturnOk_WithCreatedDatabase()
        {
            var newDatabase = new Database { Id = 1, DatabaseName = "Created Database" };

            _databaseServiceMock.Setup(s => s.InsertAsync(It.IsAny<Database>()))
                .ReturnsAsync(newDatabase);

            var result = await _controller.Post(new Database { DatabaseName = "Test Database" });

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedDatabase = Assert.IsType<Database>(okResult.Value);
            Assert.Equal("Created Database", returnedDatabase.DatabaseName);
        }

        [Fact]
        public async Task Delete_ShouldReturnOk_WhenSuccessful()
        {
            var deletedDatabase = new Database { Id = 10, DatabaseName = "Database Deleted" };

            _databaseServiceMock.Setup(s => s.DeleteAsync(10))
                .ReturnsAsync(deletedDatabase);

            var result = await _controller.Delete(10);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedDatabase = Assert.IsType<Database>(okResult.Value);
            Assert.Equal("Database Deleted", returnedDatabase.DatabaseName);
        }

        [Fact]
        public async Task Delete_ShouldReturnBadRequest_WhenExceptionThrown()
        {
            _databaseServiceMock.Setup(s => s.DeleteAsync(99))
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
            var database = new Database { Id = 5, DatabaseName = "Found Database" };

            _databaseServiceMock.Setup(s => s.GetById(5))
                .Returns(database);

            var result = _controller.GetById(5);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedDatabase = Assert.IsType<Database>(okResult.Value);
            Assert.Equal("Found Database", returnedDatabase.DatabaseName);
        }

        [Fact]
        public void GetById_ShouldReturnNotFound_WhenNull()
        {
            _databaseServiceMock.Setup(s => s.GetById(100)).Returns((Database)null!);

            var result = _controller.GetById(100);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
