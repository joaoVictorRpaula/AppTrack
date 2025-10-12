using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.DOMAIN
{
    public interface ICostCenterRepository
    {
        IQueryable<CostCenter> GetAll();
        Task<CostCenter> Delete(int id);
        Task<CostCenter> Update(CostCenter costCenter);
        Task<CostCenter> Insert(CostCenter costCenter);
        CostCenter GetById(int id);
        Task SaveChangesAsync();
    }
}
