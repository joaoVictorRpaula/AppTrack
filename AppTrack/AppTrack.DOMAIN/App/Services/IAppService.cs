using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.DOMAIN
{
    public interface IAppService
    {
        IQueryable<App> GetAll();
        Task<App> DeleteAsync(int id);
        Task<App> UpsertAsync(App app);
        App GetById(int id);
    }
}
