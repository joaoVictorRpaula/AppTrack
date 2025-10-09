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
    public class AppRepository : IAppRepository
    {
        private readonly AppTrackDbContext dbContext;
        public AppRepository(AppTrackDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public IQueryable<App> GetAll()
        {
            return this.dbContext.Apps;
        }

        public async Task<App> Delete(int id)
        {
            var app = await this.dbContext.Apps.FirstOrDefaultAsync(x => x.Id == id);
            if (app == null) return null;

            this.dbContext.Entry(app).State = EntityState.Deleted;

            await this.dbContext.SaveChangesAsync();
            return app;
        }

        public async Task<App> Update(App app)
        {
            this.dbContext.Update(app);
            await this.dbContext.SaveChangesAsync();
            return app;
        }

        public async Task<App> Insert(App app)
        {
            this.dbContext.Add(app);
            await this.dbContext.SaveChangesAsync();
            return app;
        }
    }
}
