using AppTrack.DOMAIN;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.CORE.Mapping
{
    public class SupportEmailClassMap : IEntityTypeConfiguration<SupportEmail>
    {
        public void Configure(EntityTypeBuilder<SupportEmail> builder)
        {
            builder.ToTable("SupportEmail");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.IdApp)
                .IsRequired();

            builder.HasOne(x => x.App)
                .WithMany(x => x.SupportEmail)
                .HasForeignKey(x => x.IdApp);
        }
    }
}
