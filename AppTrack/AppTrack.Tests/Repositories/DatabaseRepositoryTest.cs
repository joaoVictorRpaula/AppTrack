using AppTrack.DOMAIN;
using AppTrack.INFRA.DataAccess;
using AppTrack.INFRA.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AppTrack.Tests.Repositories
{
    public class DatabaseRepositoryTests
    {
        private readonly DbContextOptions<AppTrackDbContext> _options;
        private readonly SqliteConnection _connection;

        public DatabaseRepositoryTests()
        {
            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();

            _options = new DbContextOptionsBuilder<AppTrackDbContext>()
                .UseSqlite(_connection)
                .Options;

            using var context = new AppTrackDbContext(_options);
            context.Database.EnsureCreated();
        }

        private AppTrackDbContext CreateContext() => new(_options);

        [Fact]
        public async Task Insert_ShouldAddDatabaseToDatabase()
        {
            using var context = CreateContext();
            var repo = new DatabaseRepository(context);

            var countBefore = context.Databases.Count();

            var db = new Database
            {
                DatabaseName = "TestDB"
            };

            await repo.Insert(db);
            await repo.SaveChangesAsync();

            var countAfter = context.Databases.Count();
            Assert.Equal(countBefore + 1, countAfter);

            var inserted = context.Databases.FirstOrDefault(x => x.DatabaseName == "TestDB");
            Assert.NotNull(inserted);
        }

        [Fact]
        public async Task GetAll_ShouldReturnAllDatabases()
        {
            using var context = CreateContext();
            var repo = new DatabaseRepository(context);

            var countBefore = context.Databases.Count();

            context.Databases.Add(new Database { DatabaseName = "DB_New1" });
            context.Databases.Add(new Database { DatabaseName = "DB_New2" });
            await context.SaveChangesAsync();

            var all = repo.GetAll().ToList();
            Assert.Equal(countBefore + 2, all.Count);
            Assert.Contains(all, d => d.DatabaseName == "DB_New1");
        }

        [Fact]
        public void GetById_ShouldReturnCorrectDatabase()
        {
            using var context = CreateContext();
            var repo = new DatabaseRepository(context);

            var existing = context.Databases.FirstOrDefault();
            Assert.NotNull(existing);

            var found = repo.GetById(existing.Id);
            Assert.NotNull(found);
            Assert.Equal(existing.Id, found.Id);
        }

        [Fact]
        public async Task Update_ShouldModifyExistingDatabase()
        {
            using var context = CreateContext();
            var repo = new DatabaseRepository(context);

            var db = context.Databases.First();
            var originalCode = db.DatabaseName;

            db.DatabaseName = "UpdatedDB";
            await repo.Update(db);
            await repo.SaveChangesAsync();

            var updated = context.Databases.First(x => x.Id == db.Id);
            Assert.Equal("UpdatedDB", updated.DatabaseName);
            Assert.NotEqual(originalCode, updated.DatabaseName);
        }

        [Fact]
        public async Task Delete_ShouldMarkDatabaseAsDeleted()
        {
            using var context = CreateContext();
            var repo = new DatabaseRepository(context);

            var db = new Database { DatabaseName = "DeleteMe" };
            context.Databases.Add(db);
            await context.SaveChangesAsync();

            var countBefore = context.Databases.Count();

            var deleted = await repo.Delete(db.Id);
            Assert.NotNull(deleted);
            Assert.Equal(EntityState.Deleted, context.Entry(deleted).State);

            await repo.SaveChangesAsync();
            var countAfter = context.Databases.Count();

            Assert.Equal(countBefore - 1, countAfter);
        }

        [Fact]
        public async Task Delete_ShouldReturnNull_WhenDatabaseNotFound()
        {
            using var context = CreateContext();
            var repo = new DatabaseRepository(context);

            var result = await repo.Delete(99999);

            Assert.Null(result);
        }

        ~DatabaseRepositoryTests()
        {
            _connection.Close();
            _connection.Dispose();
        }
    }
}
