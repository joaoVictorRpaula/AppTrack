using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.DOMAIN
{
    public interface IDatabaseService
    {
        IQueryable<Database> GetAll();
        Task<Database> DeleteAsync(int id);
        Task<Database> UpdateAsync(Database database);
        Task<Database> InsertAsync(Database database);
        Database GetById(int id);
    }
}
