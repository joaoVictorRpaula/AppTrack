using AppTrack.DOMAIN;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.CORE.Services
{
    public class CostCenterService : ICostCenterService
    {
        private readonly ICostCenterRepository costCenterRepository;
        public CostCenterService(ICostCenterRepository costCenterRepository)
        {
            this.costCenterRepository = costCenterRepository;
        }

        public async Task<CostCenter> DeleteAsync(int id)
        {
            var costCenter = await this.costCenterRepository.Delete(id);
            await this.costCenterRepository.SaveChangesAsync();
            return costCenter;
        }

        public IQueryable<CostCenter> GetAll()
        {
            return this.costCenterRepository.GetAll();
        }

        public CostCenter GetById(int id)
        {
            return this.costCenterRepository.GetById(id);
        }

        public async Task<CostCenter> InsertAsync(CostCenter costCenter)
        {
            var costCenterDb = await this.costCenterRepository.Insert(costCenter);
            await this.costCenterRepository.SaveChangesAsync();
            return costCenterDb;
        }

        public async Task<CostCenter> UpdateAsync(CostCenter costCenter)
        {
            var costCenterDb = this.costCenterRepository.Update(costCenter);
            await this.costCenterRepository.SaveChangesAsync();
            return costCenterDb;
        }
    }
}
