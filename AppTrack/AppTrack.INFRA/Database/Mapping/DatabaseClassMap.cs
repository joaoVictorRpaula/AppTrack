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
    public class DatabaseClassMap : IEntityTypeConfiguration<Database>
    {
        public void Configure(EntityTypeBuilder<Database> builder)
        {
            builder.ToTable("Database");
            builder.HasKey(x => x.Id);

            builder.HasQueryFilter(x => x.DeletedAt == null);

            builder.Property(x => x.Id)
                .HasColumnName("Id");

            builder.Property(x => x.DatabaseName)
                  .IsRequired()
                  .HasMaxLength(100);

            builder.Property(x => x.CreatedAt)
                  .IsRequired();

            builder.Property(x => x.ModifiedAt);

            builder.Property(x => x.DeletedAt);

            builder.HasMany(x => x.App)
               .WithOne(x => x.Database)
               .HasForeignKey(x => x.IdDatabase);

            builder.HasData(
            new Database { Id = 1, DatabaseName = "SQL Server", CreatedAt = new DateTime(2025, 10, 01), ModifiedAt = null, DeletedAt = null },
            new Database { Id = 2, DatabaseName = "Oracle", CreatedAt = new DateTime(2025,10,01), ModifiedAt = null, DeletedAt = null },
            new Database { Id = 3, DatabaseName = "MySQL", CreatedAt = new DateTime(2025,10,01), ModifiedAt = null, DeletedAt = null }
        );
        }
    }
}
