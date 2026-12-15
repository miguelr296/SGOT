using Clivera.Domain.Catalog;
using Clivera.Domain.Parameters;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clivera.Infrastructure.Data
{
    public class CliveraDbContext : DbContext
    {
        public CliveraDbContext(DbContextOptions<CliveraDbContext> options)
        : base(options)
        {
        }
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<GarmentType> GarmentTypes => Set<GarmentType>();
        public DbSet<BusinessParameter> BusinessParameters => Set<BusinessParameter>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CliveraDbContext).Assembly);
        }
    }
}
