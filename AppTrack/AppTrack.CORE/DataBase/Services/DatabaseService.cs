using AppTrack.DOMAIN;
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
            var databaseDb = await this.databaseRepository.Delete(id);
            await this.databaseRepository.SaveChangesAsync();
            return databaseDb;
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
