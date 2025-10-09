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
    public class SupportEmailClassMap : IEntityTypeConfiguration<SupportEmail>
    {
        public void Configure(EntityTypeBuilder<SupportEmail> builder)
        {
            builder.ToTable("SupportEmail");
            builder.HasKey(x => x.Id);

            builder.HasQueryFilter(x => x.DeletedAt == null);

            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.IdApp)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                  .IsRequired();

            builder.Property(x => x.ModifiedAt);

            builder.Property(x => x.DeletedAt);

            builder.HasOne(x => x.App)
                .WithMany(x => x.SupportEmail)
                .HasForeignKey(x => x.IdApp);
        }
    }
}
