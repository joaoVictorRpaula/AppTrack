using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.DOMAIN
{
    public interface IDatabaseRepository
    {
        IQueryable<Database> GetAll();
        Task<Database> Delete(int id);
        Task<Database> Update(Database database);
        Task<Database> Insert(Database database);
        Database GetById(int id);
        Task SaveChangesAsync();
    }
}
