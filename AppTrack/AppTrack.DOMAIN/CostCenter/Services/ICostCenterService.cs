using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.DOMAIN
{
    public interface ICostCenterService
    {
        IQueryable<CostCenter> GetAll();
        Task<CostCenter> DeleteAsync(int id);
        Task<CostCenter> UpdateAsync(CostCenter costCenter);
        Task<CostCenter> InsertAsync(CostCenter costCenter);
        CostCenter GetById(int id);
    }
}
