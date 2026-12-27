using Clivera.Domain.Catalog;
using Clivera.Domain.Closures;
using Clivera.Domain.Customers;
using Clivera.Domain.Designs;
using Clivera.Domain.Orders;
using Clivera.Domain.Parameters;
using Clivera.Domain.Payments;
using Clivera.Domain.Receivables;
using Clivera.Domain.Users;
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
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Design> Designs => Set<Design>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderLine> OrderLines => Set<OrderLine>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Receivable> Receivables => Set<Receivable>();
        public DbSet<OperationalClosure> OperationalClosures => Set<OperationalClosure>();
        public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CliveraDbContext).Assembly);
        }
    }
}
