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
    public class CostCenterRepositoryTests
    {
        private readonly DbContextOptions<AppTrackDbContext> _options;
        private readonly SqliteConnection _connection;

        public CostCenterRepositoryTests()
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
        public async Task Insert_ShouldAddCostCenterToDatabase()
        {
            using var context = CreateContext();
            var repo = new CostCenterRepository(context);

            var countBefore = context.CostCenters.Count();

            var costCenter = new CostCenter
            {
                CostCenterCode = "Test CostCenter"
            };

            await repo.Insert(costCenter);
            await repo.SaveChangesAsync();

            var countAfter = context.CostCenters.Count();

            Assert.Equal(countBefore + 1, countAfter);

            Assert.Contains(context.CostCenters, c => c.CostCenterCode == "Test CostCenter");
        }


        [Fact]
        public async Task GetAll_ShouldReturnAllCostCenters()
        {
            using var context = CreateContext();
            var repo = new CostCenterRepository(context);

            var countBefore = repo.GetAll().Count();

            context.CostCenters.AddRange(
                new CostCenter { CostCenterCode = "Test CostCenter" },
                new CostCenter { CostCenterCode = "Test CostCenter 2" }
            );
            await context.SaveChangesAsync();

            var costCenters = repo.GetAll().ToList();
            var countAfter = costCenters.Count;

            Assert.Equal(countBefore + 2, countAfter);

            Assert.Contains(costCenters, a => a.CostCenterCode == "Test CostCenter");
        }


        [Fact]
        public async Task GetById_ShouldReturnCorrectCostCenter()
        {
            using var context = CreateContext();
            var costCenter = new CostCenter
            {
                CostCenterCode = "Unique CostCenter"
            };
            context.CostCenters.Add(costCenter);
            await context.SaveChangesAsync();

            var repo = new CostCenterRepository(context);
            var found = repo.GetById(costCenter.Id);

            Assert.NotNull(found);
            Assert.Equal("Unique CostCenter", found.CostCenterCode);
        }

        [Fact]
        public async Task Delete_ShouldMarkCostCenterAsDeleted()
        {
            using var context = CreateContext();
            var costCenter = new CostCenter
            {
                CostCenterCode = "Test CostCenter"
            };

            context.CostCenters.Add(costCenter);
            await context.SaveChangesAsync();

            var repo = new CostCenterRepository(context);
            var deleted = await repo.Delete(costCenter.Id);

            Assert.NotNull(deleted);
            Assert.Equal(EntityState.Deleted, context.Entry(deleted).State);
        }

        [Fact]
        public async Task Update_ShouldModifyExistingCostCenter()
        {
            using var context = CreateContext();

            var costCenter = new CostCenter
            {
                CostCenterCode = "Test CostCenter"
            };

            context.CostCenters.Add(costCenter);
            await context.SaveChangesAsync();

            var repo = new CostCenterRepository(context);

            costCenter.CostCenterCode = "NewName";
            await repo.Update(costCenter);
            await repo.SaveChangesAsync();

            var updated = context.CostCenters.First(c => c.Id == costCenter.Id);

            Assert.Equal("NewName", updated.CostCenterCode);
        }

        [Fact]
        public async Task Delete_ShouldReturnNull_WhenCostCenterNotFound()
        {
            using var context = CreateContext();
            var repo = new CostCenterRepository(context);

            var result = await repo.Delete(999);

            Assert.Null(result);
        }
        ~CostCenterRepositoryTests()
        {
            _connection.Close();
            _connection.Dispose();
        }
    }
}
