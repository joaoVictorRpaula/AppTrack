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
    public class CostCenterRepository : ICostCenterRepository
    {
        private readonly AppTrackDbContext dbContext;
        public CostCenterRepository(AppTrackDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public IQueryable<CostCenter> GetAll()
        {
            return this.dbContext.CostCenters;
        }

        public async Task<CostCenter> Delete(int id)
        {
            var costCenter = await this.dbContext.CostCenters.FirstOrDefaultAsync(x => x.Id == id);
            if (costCenter == null) return null;

            this.dbContext.Entry(costCenter).State = EntityState.Deleted;

            await this.dbContext.SaveChangesAsync();
            return costCenter;
        }

        public async Task<CostCenter> Update(CostCenter costcenter)
        {
            this.dbContext.Update(costcenter);
            await this.dbContext.SaveChangesAsync();
            return costcenter;
        }

        public async Task<CostCenter> Insert(CostCenter costcenter)
        {
            this.dbContext.Add(costcenter);
            await this.dbContext.SaveChangesAsync();
            return costcenter;
        }

        public CostCenter GetById(int id)
        {
            var costCenterDb = this.dbContext.CostCenters.FirstOrDefault(x => x.Id == id);

            return costCenterDb;
        }
    }
}
