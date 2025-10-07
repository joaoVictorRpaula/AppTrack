using Microsoft.EntityFrameworkCore;
using AppTrack.CORE.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.CORE.DataAccess
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
          : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            this.ReadClassesMap(builder);
            base.OnModelCreating(builder);
        }
    }
}
