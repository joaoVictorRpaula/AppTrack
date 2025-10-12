using AppTrack.DOMAIN;
using AppTrack.INFRA.DataAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.INFRA.Repositories
{
    public class DatabaseRepository : IDatabaseRepository
    {
        private readonly AppTrackDbContext dbContext;
        public DatabaseRepository(AppTrackDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public IQueryable<Database> GetAll()
        {
            return this.dbContext.Databases;
        }

        public async Task<Database> Delete(int id)
        {
            var database = await this.dbContext.Databases.FirstOrDefaultAsync(x => x.Id == id);
            if (database == null) return null;

            this.dbContext.Entry(database).State = EntityState.Deleted;

            await this.dbContext.SaveChangesAsync();
            return database;
        }

        public async Task<Database> Update(Database database)
        {
            this.dbContext.Update(database);
            await this.dbContext.SaveChangesAsync();
            return database;
        }

        public async Task<Database> Insert(Database database)
        {
            this.dbContext.Add(database);
            await this.dbContext.SaveChangesAsync();
            return database;
        }

        public Database GetById(int id)
        {
            var databaseDb = this.dbContext.Databases.FirstOrDefault(x => x.Id == id);

            return databaseDb;
        }
    }
}
