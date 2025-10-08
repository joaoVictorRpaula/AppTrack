using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppTrack.INFRA.Base.Domain;

namespace AppTrack.INFRA.Base.Core
{
    public class BaseService<TEntity, TRepository> : IBaseService<TEntity>
        where TEntity : class
        where TRepository : IBaseRepository<TEntity>
    {

        private readonly TRepository objRepository;

        public BaseService(TRepository objRepository)
        {
            this.objRepository = objRepository;
        }

        public virtual IQueryable<TEntity> GetAll()
        {
            return objRepository.GetAll();
        }
    }
}
