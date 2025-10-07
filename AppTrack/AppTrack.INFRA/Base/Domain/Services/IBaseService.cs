using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.INFRA.Base.Domain
{
    public interface IBaseService<TEntity>
        where TEntity : class
    {
        public IQueryable<TEntity> GetAll();
    }
}
