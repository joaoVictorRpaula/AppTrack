using AppTrack.DOMAIN;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.INFRA.Mapping
{
    public class CostCenterClassMap : IEntityTypeConfiguration<CostCenter>
    {
        public void Configure(EntityTypeBuilder<CostCenter> builder)
        {
            builder.ToTable("CostCenter");
            builder.HasKey(x => x.Id);

            builder.HasQueryFilter(x => x.DeletedAt == null);

            builder.Property(x => x.Id)
                .HasColumnName("Id");

            builder.Property(x => x.CostCenterCode)
                  .IsRequired()
                  .HasMaxLength(100);

            builder.Property(x => x.CreatedAt)
                  .IsRequired();

            builder.Property(x => x.ModifiedAt);

            builder.Property(x => x.DeletedAt);

            builder.HasMany(x => x.App)
               .WithOne(x => x.CostCenter)
               .HasForeignKey(x => x.IdCostCenter);

            builder.HasData(
            new CostCenter { Id = 1, CostCenterCode = "ABC112", CreatedAt = new DateTime(2025, 10, 01), ModifiedAt = null, DeletedAt = null },
            new CostCenter { Id = 2, CostCenterCode = "ABC306", CreatedAt = new DateTime(2025,10,01), ModifiedAt = null, DeletedAt = null },
            new CostCenter { Id = 3, CostCenterCode = "ABC909", CreatedAt = new DateTime(2025,10,01), ModifiedAt = null, DeletedAt = null },
            new CostCenter { Id = 4, CostCenterCode = "ABC444", CreatedAt = new DateTime(2025,10,01), ModifiedAt = null, DeletedAt = null }
        );
        }
    }
}
