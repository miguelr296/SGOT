using Clivera.Domain.Closures;
using Clivera.Domain.Customers;
using Clivera.Domain.Orders;
using Clivera.Domain.Receivables;
using Clivera.Domain.Users;
using Clivera.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Clivera.Infrastructure.Tests.Data
{
    public class ModelConstraintsTests
    {
        private const string ConnectionString = "Data Source=:memory:;Foreign Keys=True";

        [Fact]
        public void Model_WhenInspected_HasKeysForeignKeysMaxLengthsAndPrecision()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using var context = CreateContext(connection);
            var model = context.Model;

            Assert.All(model.GetEntityTypes(), entityType => Assert.NotNull(entityType.FindPrimaryKey()));
            Assert.All(
                model.GetEntityTypes().SelectMany(entityType => entityType.GetForeignKeys()),
                foreignKey => Assert.True(foreignKey.IsRequired));

            var properties = model.GetEntityTypes()
                .SelectMany(entityType => entityType.GetProperties())
                .ToList();

            Assert.All(
                properties.Where(property => property.ClrType == typeof(string)),
                property => Assert.NotNull(property.GetMaxLength()));

            Assert.All(
                properties.Where(property => property.ClrType == typeof(decimal)),
                property =>
                {
                    Assert.NotNull(property.GetPrecision());
                    Assert.Equal(2, property.GetScale());
                });
        }

        [Fact]
        public void SaveChanges_WithDuplicateReceivableForOrder_ThrowsDbUpdateException()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using var context = CreateContext(connection);
            var order = CreateOrder(context);

            var firstReceivable = new Receivable(order);
            context.Receivables.Add(firstReceivable);
            context.SaveChanges();
            context.Entry(firstReceivable).State = EntityState.Detached;

            context.Receivables.Add(new Receivable(order));
            var exception = Assert.Throws<DbUpdateException>(() => context.SaveChanges());

            Assert.Contains("UNIQUE constraint failed", exception.InnerException?.Message);
        }

        [Fact]
        public void SaveChanges_WithDuplicateOperationalClosureForOrder_ThrowsDbUpdateException()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using var context = CreateContext(connection);
            var order = CreateOrder(context);

            var firstClosure = new OperationalClosure(order, new DateTime(2026, 12, 26, 18, 0, 0), 120, 130);
            context.OperationalClosures.Add(firstClosure);
            context.SaveChanges();
            context.Entry(firstClosure).State = EntityState.Detached;

            context.OperationalClosures.Add(new OperationalClosure(order, new DateTime(2026, 12, 26, 19, 0, 0), 120, 140));
            var exception = Assert.Throws<DbUpdateException>(() => context.SaveChanges());

            Assert.Contains("UNIQUE constraint failed", exception.InnerException?.Message);
        }

        [Fact]
        public void Database_WhenInsertingOrphanReceivable_RejectsRow()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using var context = CreateContext(connection);
            context.Database.EnsureCreated();

            var exception = Assert.Throws<SqliteException>(() =>
                context.Database.ExecuteSqlRaw(
                    "INSERT INTO Receivables (OrderId, Status) VALUES (999, 'Pending')"));

            Assert.Contains("FOREIGN KEY constraint failed", exception.Message);
        }

        [Fact]
        public void Database_WhenInsertingOutOfRangeStitchCount_RejectsRow()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using var context = CreateContext(connection);
            context.Database.EnsureCreated();

            var exception = Assert.Throws<SqliteException>(() =>
                context.Database.ExecuteSqlRaw(
                    "INSERT INTO Designs (Name, StitchCount) VALUES ('Test', 500001)"));

            Assert.Contains("CHECK constraint failed", exception.Message);
        }

        [Fact]
        public void Database_WhenUpdatingOrderWithUnknownStatus_RejectsRow()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using var context = CreateContext(connection);
            var order = CreateOrder(context);

            var exception = Assert.Throws<SqliteException>(() =>
                context.Database.ExecuteSqlInterpolated(
                    $"UPDATE Orders SET Status = 'Unknown' WHERE Id = {order.Id}"));

            Assert.Contains("CHECK constraint failed", exception.Message);
        }

        private static CliveraDbContext CreateContext(SqliteConnection connection)
        {
            var options = new DbContextOptionsBuilder<CliveraDbContext>()
                .UseSqlite(connection)
                .Options;

            return new CliveraDbContext(options);
        }

        private static Order CreateOrder(CliveraDbContext context)
        {
            context.Database.EnsureCreated();

            var role = context.Roles.Single(role => role.Name == "Operador");
            var customer = new Customer(CustomerType.Person, "Ana Perez", "987654321", "12345678");
            var user = new User("operador", "hash", "Operador", role);
            var order = new Order(
                customer,
                user,
                new DateTime(2026, 12, 26, 18, 0, 0),
                true,
                120,
                new DateTime(2026, 12, 26, 9, 0, 0));

            context.Orders.Add(order);
            context.SaveChanges();
            return order;
        }
    }
}
