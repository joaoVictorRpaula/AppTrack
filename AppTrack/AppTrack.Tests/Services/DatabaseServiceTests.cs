using AppTrack.CORE.Services;
using AppTrack.DOMAIN;
using Moq;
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
                .ReturnsAsync(db);

            var result = await _service.UpdateAsync(db);

            Assert.Equal("UpdatedDB", result.DatabaseName);
            _databaseRepoMock.Verify(r => r.Update(It.IsAny<Database>()), Times.Once);
            _databaseRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldCallDeleteAndSaveChanges()
        {
            var db = new Database { Id = 5, DatabaseName = "DelDB" };
            _databaseRepoMock.Setup(r => r.Delete(5))
                .ReturnsAsync(db);

            var result = await _service.DeleteAsync(5);

            Assert.Equal("DelDB", result.DatabaseName);
            _databaseRepoMock.Verify(r => r.Delete(5), Times.Once);
            _databaseRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
    }
}
