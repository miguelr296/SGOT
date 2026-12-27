using Clivera.Domain.Orders;
using Clivera.Domain.Payments;

namespace Clivera.Domain.Receivables
{
    public class Receivable
    {
        public int Id { get; private set; }
        public int OrderId { get; private set; }
        public Order Order { get; private set; } = null!;
        public PaymentStatus Status { get; private set; }

        private Receivable() { }

        public Receivable(Order order)
        {
            Order = order;
            Status = PaymentStatus.Pending;
        }

        public decimal CalculatePaidAmount()
        {
            return Order.Payments.Sum(p => p.Amount);
        }

        public decimal CalculateOutstandingBalance()
        {
            return Order.CalculateBalance();
        }
    }
}
