using Clivera.Domain.Catalog;
using Clivera.Domain.Customers;
using Clivera.Domain.Designs;
using Clivera.Domain.Orders;
using Clivera.Domain.Payments;
using Clivera.Domain.Users;

namespace Clivera.Domain.Tests.Orders
{
    public class OrderTests
    {
        [Fact]
        public void CalculateBalance_WithPartialAdvance_ReturnsRemainingBalance()
        {
            var customer = new Customer(CustomerType.Person, "Ana Perez", "987654321", "12345678");
            var role = new Role("Operador");
            var user = new User("operador", "hash", "Operador", role);
            var garmentType = new GarmentType("Polo");
            var design = new Design("Logo pecho");
            var order = new Order(
                customer,
                user,
                new DateTime(2026, 12, 20, 18, 0, 0),
                true,
                120,
                new DateTime(2026, 12, 16, 9, 0, 0),
                discount: 10m);

            order.AddLine(garmentType, design, 2, 50m, "Bordado pecho", 10m, 5m);
            order.AddPayment(30m, PaymentMethod.Cash, new DateTime(2026, 12, 16, 9, 5, 0));

            var balance = order.CalculateBalance();

            Assert.Equal(60m, balance);
        }
    }
}
