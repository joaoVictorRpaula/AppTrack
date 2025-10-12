using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.DOMAIN
{
    public interface IAppRepository
    {
        IQueryable<App> GetAll();
        Task<App> Delete(int id);
        Task<App> Update(App app);
        Task<App> Insert(App app);
        Task SaveChangesAsync();
        App GetById(int id);
    }
}
