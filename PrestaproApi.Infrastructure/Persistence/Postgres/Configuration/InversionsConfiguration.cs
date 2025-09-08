using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrestaproApi.Domain.Entities.Sql;

namespace PrestaproApi.Infrastructure.Persistence.Postgres.Configuration
{
    internal class InversionsConfiguration : IEntityTypeConfiguration<Inversion>
    {
        public void Configure(EntityTypeBuilder<Inversion> builder)
        {
            builder.ToTable("Inversions");

            builder.HasKey(i => i.InversionId);

            builder.HasIndex(i => i.BranchId);

            builder.HasOne(b => b.Branch)
                .WithMany(b => b.Inversions)
                .HasForeignKey(b => b.BranchId);

            builder.HasOne(inv => inv.Investor)
                .WithMany(inv => inv.Inversions)
                .HasForeignKey(inv => inv.InversionId);

        }
    }
}
