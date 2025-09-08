using Microsoft.EntityFrameworkCore;
using PrestaproApi.Domain.Entities.Postgres;
using PrestaproApi.Domain.Entities.Postgres.Shared;
using PrestaproApi.Domain.Entities.Sql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrestaproApi.Infrastructure.Persistence.Postgres
{
    public class PrestaproDbContext(DbContextOptions<PrestaproDbContext> options) : DbContext(options)
    {
        public DbSet<Branch> Branches { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Investor> Investors { get; set; }
        public DbSet<Inversion> Inversions { get; set; }
        public DbSet<Address> Addresses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Branch>(entity =>
            {
                entity.ToTable("Branches");
                entity.HasKey(i => i.BranchId);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(i => i.UserId);
            });

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PrestaproDbContext).Assembly);
        }
    }
}
