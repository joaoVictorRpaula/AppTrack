using AppTrack.DOMAIN;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.INFRA.Mapping
{
    public class AppClassMap : IEntityTypeConfiguration<App>
    {
        public void Configure(EntityTypeBuilder<App> builder)
        {
            builder.ToTable("App");
            builder.HasKey(x => x.Id);

            builder.HasQueryFilter(x => x.DeletedAt == null);

            builder.Property(x => x.Id)
                .HasColumnName("Id");

            builder.Property(x => x.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            builder.Property(x => x.Code)
                  .HasMaxLength(50);

            builder.Property(x => x.InstallationLocation)
                  .HasMaxLength(200);

            builder.Property(x => x.Status)
                  .HasMaxLength(1)
                  .IsRequired();

            builder.Property(x => x.CreatedAt)
                  .IsRequired();

            builder.Property(x => x.ModifiedAt);

            builder.Property(x => x.DeletedAt);

            builder.HasMany(x => x.SupportEmail)
               .WithOne(x => x.App)
               .HasForeignKey(x => x.IdApp);
        }
    }
}
