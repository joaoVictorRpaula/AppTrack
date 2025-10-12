using AppTrack.DOMAIN;
using AppTrack.INFRA.DataAccess;
using AppTrack.INFRA.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AppTrack.Tests.Repositories
{
    public class AppRepositoryTests
    {
        private readonly DbContextOptions<AppTrackDbContext> _options;
        private readonly SqliteConnection _connection;

        public AppRepositoryTests()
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
        public async Task Insert_ShouldAddAppToDatabase()
        {
            using var context = CreateContext();
            var repo = new AppRepository(context);

            var app = new App
            {
                Name = "Test App",
                Code = "APP001",
                InstallationLocation = "Server1",
                IdCostCenter = 1,
                IdDatabase = 1,
                Status = 1,
                SupportEmail = new List<SupportEmail> { new SupportEmail { Email = "support@app.com" } }
            };

            await repo.Insert(app);
            await repo.SaveChangesAsync();

            var count = context.Apps.Count();
            Assert.Equal(1, count);
        }

        [Fact]
        public async Task GetAll_ShouldReturnAllApps()
        {
            using var context = CreateContext();
            context.Apps.AddRange(
                new App { Name = "A1", Code = "001", InstallationLocation = "Server1", IdCostCenter = 1, IdDatabase = 1, Status = 1 },
                new App { Name = "A2", Code = "002", InstallationLocation = "Server1", IdCostCenter = 2, IdDatabase = 2, Status = 1 }
            );
            await context.SaveChangesAsync();

            var repo = new AppRepository(context);

            var apps = repo.GetAll().ToList();
            Assert.Equal(2, apps.Count);
            Assert.Contains(apps, a => a.Name == "A1");
        }

        [Fact]
        public async Task GetById_ShouldReturnCorrectApp()
        {
            using var context = CreateContext();
            var app = new App
            {
                Name = "Unique App",
                Code = "UNIQ",
                InstallationLocation = "Server1",
                IdCostCenter = 1,
                IdDatabase = 1,
                Status = 1,
                SupportEmail = new List<SupportEmail> { new SupportEmail { Email = "unique@app.com" } }
            };
            context.Apps.Add(app);
            await context.SaveChangesAsync();

            var repo = new AppRepository(context);
            var found = repo.GetById(app.Id);

            Assert.NotNull(found);
            Assert.Equal("Unique App", found.Name);
            Assert.NotNull(found.SupportEmail);
            Assert.Contains(found.SupportEmail, e => e.Email == "unique@app.com");
        }

        [Fact]
        public async Task Delete_ShouldMarkAppAsDeleted()
        {
            using var context = CreateContext();
            var app = new App
            {
                Name = "ToDelete",
                Code = "DEL",
                InstallationLocation = "Server1",
                IdCostCenter = 1,
                IdDatabase = 1,
                Status = 1
            };
            context.Apps.Add(app);
            await context.SaveChangesAsync();

            var repo = new AppRepository(context);
            var deleted = await repo.Delete(app.Id);

            Assert.NotNull(deleted);
            Assert.Equal(EntityState.Deleted, context.Entry(deleted).State);
        }

        [Fact]
        public async Task Update_ShouldModifyExistingApp()
        {
            using var context = CreateContext();
            var app = new App
            {
                Name = "OldName",
                Code = "U01",
                InstallationLocation = "Server1",
                IdCostCenter = 1,
                IdDatabase = 1,
                Status = 1
            };
            context.Apps.Add(app);
            await context.SaveChangesAsync();

            var repo = new AppRepository(context);

            app.Name = "NewName";
            await repo.Update(app);
            await repo.SaveChangesAsync();

            var updated = context.Apps.First();
            Assert.Equal("NewName", updated.Name);
        }

        [Fact]
        public async Task Delete_ShouldReturnNull_WhenAppNotFound()
        {
            using var context = CreateContext();
            var repo = new AppRepository(context);

            var result = await repo.Delete(999);

            Assert.Null(result);
        }
        ~AppRepositoryTests()
        {
            _connection.Close();
            _connection.Dispose();
        }
    }
}
