using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.INFRA.Base.Domain
{
    public interface IBaseRepository<T>
        where T : class
    {
        public IQueryable<T> GetAll();
    }
}
