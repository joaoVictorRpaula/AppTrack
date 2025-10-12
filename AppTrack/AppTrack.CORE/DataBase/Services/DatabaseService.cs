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
            return await this.databaseRepository.Delete(id);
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
            return await this.databaseRepository.Insert(database);
        }

        public async Task<Database> UpdateAsync(Database database)
        {
            return await this.databaseRepository.Update(database);
        }
    }
}
