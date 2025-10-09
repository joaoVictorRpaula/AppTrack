using Microsoft.EntityFrameworkCore;
using AppTrack.INFRA.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppTrack.DOMAIN;
using System.Reflection.Emit;

namespace AppTrack.INFRA.DataAccess
{
    public class AppTrackDbContext : DbContext
    {
        public DbSet<App> Apps => Set<App>();
        public DbSet<Database> Databases => Set<Database>();
        public DbSet<CostCenter> CostCenters => Set<CostCenter>();
        public AppTrackDbContext(DbContextOptions<AppTrackDbContext> options)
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
