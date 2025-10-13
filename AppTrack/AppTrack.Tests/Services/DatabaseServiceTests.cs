using AppTrack.CORE.Services;
using AppTrack.DOMAIN;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AppTrack.Tests.Services
{
    public class DatabaseServiceTests
    {
        private readonly Mock<IDatabaseRepository> _databaseRepoMock;
        private readonly DatabaseService _service;

        public DatabaseServiceTests()
        {
            _databaseRepoMock = new Mock<IDatabaseRepository>();
            _service = new DatabaseService(_databaseRepoMock.Object);
        }

        [Fact]
        public void GetAll_ShouldReturnQueryable()
        {
            var databases = new List<Database>
            {
                new Database { Id = 1, DatabaseName = "DB1" },
                new Database { Id = 2, DatabaseName = "DB2" }
            }.AsQueryable();

            _databaseRepoMock.Setup(r => r.GetAll()).Returns(databases);

            var result = _service.GetAll();

            Assert.Equal(2, result.Count());
            Assert.Contains(result, d => d.DatabaseName == "DB1");
        }

        [Fact]
        public void GetById_ShouldReturnCorrectDatabase()
        {
            var db = new Database { Id = 1, DatabaseName = "MainDB" };
            _databaseRepoMock.Setup(r => r.GetById(1)).Returns(db);

            var result = _service.GetById(1);

            Assert.NotNull(result);
            Assert.Equal("MainDB", result.DatabaseName);
        }

        [Fact]
        public async Task InsertAsync_ShouldCallInsertAndSaveChanges()
        {
            var db = new Database { Id = 1, DatabaseName = "NewDB" };
            _databaseRepoMock.Setup(r => r.Insert(It.IsAny<Database>()))
                .ReturnsAsync(db);

            var result = await _service.InsertAsync(db);

            Assert.Equal("NewDB", result.DatabaseName);
            _databaseRepoMock.Verify(r => r.Insert(It.IsAny<Database>()), Times.Once);
            _databaseRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldCallUpdateAndSaveChanges()
        {
            var db = new Database { Id = 1, DatabaseName = "UpdatedDB" };
            _databaseRepoMock.Setup(r => r.Update(It.IsAny<Database>()))
                .Returns(db);

            var result = await _service.UpdateAsync(db);

            Assert.Equal("UpdatedDB", result.DatabaseName);
            _databaseRepoMock.Verify(r => r.Update(It.IsAny<Database>()), Times.Once);
            _databaseRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDelete_WhenNoAppLinked()
        {
            var db = new Database
            {
                Id = 5,
                DatabaseName = "DB_NoApp",
                App = new List<App>()
            };

            var allDatabases = new List<Database> { db }.AsQueryable();

            _databaseRepoMock.Setup(r => r.GetAll()).Returns(allDatabases);
            _databaseRepoMock.Setup(r => r.Delete(5)).ReturnsAsync(db);

            var result = await _service.DeleteAsync(5);

            Assert.Equal("DB_NoApp", result.DatabaseName);
            _databaseRepoMock.Verify(r => r.Delete(5), Times.Once);
            _databaseRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowException_WhenDatabaseNotFound()
        {
            var allDatabases = new List<Database>().AsQueryable();
            _databaseRepoMock.Setup(r => r.GetAll()).Returns(allDatabases);

            var ex = await Assert.ThrowsAsync<Exception>(() => _service.DeleteAsync(99));

            Assert.Equal("There is no Database with Id 99", ex.Message);
            _databaseRepoMock.Verify(r => r.Delete(It.IsAny<int>()), Times.Never);
            _databaseRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowException_WhenDatabaseHasLinkedApps()
        {
            var db = new Database
            {
                Id = 1,
                DatabaseName = "DB_Linked",
                App = new List<App> { new App { Id = 10, Name = "APP001" } }
            };

            var allDatabases = new List<Database> { db }.AsQueryable();
            _databaseRepoMock.Setup(r => r.GetAll()).Returns(allDatabases);

            var ex = await Assert.ThrowsAsync<Exception>(() => _service.DeleteAsync(1));

            Assert.Equal($"The database '{db.DatabaseName}' is currently linked to one or more applications. Please remove the associations before deleting it.", ex.Message);
            _databaseRepoMock.Verify(r => r.Delete(It.IsAny<int>()), Times.Never);
            _databaseRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        }
    }
}
