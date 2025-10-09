using AppTrack.DOMAIN;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.CORE.Services
{
    public class AppService : IAppService
    {
        private readonly IAppRepository appRepository;
        public AppService(IAppRepository appRepository)
        {
            this.appRepository = appRepository;
        }

        public async Task<App> DeleteAsync(int id)
        {
            return await this.appRepository.Delete(id);
        }

        public IQueryable<App> GetAll()
        {
            return this.appRepository.GetAll();
        }

        public async Task<App> InsertAsync(App app)
        {
            return await this.appRepository.Insert(app);
        }

        public async Task<App> UpdateAsync(App app)
        {
            return await this.appRepository.Update(app);
        }
    }
}
