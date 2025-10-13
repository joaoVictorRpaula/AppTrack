using AppTrack.DOMAIN;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.CORE.Services
{
    public class DatabaseService : IDatabaseService
    {
        private readonly IDatabaseRepository databaseRepository;
        public DatabaseService(IDatabaseRepository databaseRepository)
        {
            this.databaseRepository = databaseRepository;
        }

        public async Task<Database> DeleteAsync(int id)
        {
            var databaseDb = this.databaseRepository
              .GetAll()
              .AsNoTracking()
              .Include(x => x.App)
              .FirstOrDefault(x => x.Id == id);

            if (databaseDb == null)
            {
                throw new Exception($"There is no Database with Id {id}");
            }

            if (databaseDb.App.Any())
            {
                throw new Exception($"The database '{databaseDb.DatabaseName}' is currently linked to one or more applications. Please remove the associations before deleting it.");
            }

            var database = await this.databaseRepository.Delete(id);
            await this.databaseRepository.SaveChangesAsync();
            return database;
        }

        public IQueryable<Database> GetAll()
        {
            return this.databaseRepository.GetAll();
        }

        public Database GetById(int id)
        {
            return this.databaseRepository.GetById(id);
        }

        public async Task<Database> InsertAsync(Database database)
        {
            var databaseDb = await this.databaseRepository.Insert(database);
            await this.databaseRepository.SaveChangesAsync();
            return databaseDb;
        }

        public async Task<Database> UpdateAsync(Database database)
        {
            var databaseDb = this.databaseRepository.Update(database);
            await this.databaseRepository.SaveChangesAsync();
            return databaseDb;
        }
    }
}
