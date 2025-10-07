using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppTrack.INFRA.Base.Domain;

namespace AppTrack.INFRA.Base.Core
{
    public class BaseRepository<TEntity, TDbContext> : IBaseRepository<TEntity>
        where TEntity : class
        where TDbContext : DbContext
    {
        private DbSet<TEntity> _dbSet;
        public DbSet<TEntity> DbSet => _dbSet;
        public DbContext Context { get; private set; }

        public BaseRepository(TDbContext context)
        {
            Context = context;
            _dbSet = context.Set<TEntity>();
        }

        public IQueryable<TEntity> GetAll()
        {
            return _dbSet;
        }
    }
}
