using Clivera.Domain.Catalog;
using Clivera.Domain.Customers;
using Clivera.Domain.Designs;
using Clivera.Domain.Payments;
using Clivera.Domain.Users;

namespace Clivera.Domain.Orders
{
    public class Order
    {
        private readonly List<OrderLine> _lines = new();
        private readonly List<Payment> _payments = new();

        public int Id { get; private set; }
        public int CustomerId { get; private set; }
        public Customer Customer { get; private set; } = null!;
        public int EstimatedByUserId { get; private set; }
        public User EstimatedBy { get; private set; } = null!;
        public DateTime CommitmentDate { get; private set; }
        public bool MaterialsInStock { get; private set; }
        public int EstimatedMinutes { get; private set; }
        public int? CalculatedMinutes { get; private set; }
        public decimal Discount { get; private set; }
        public OrderStatus Status { get; private set; }
        public DateTime EstimatedAt { get; private set; }
        public IReadOnlyCollection<Payment> Payments => _payments;
        public IReadOnlyCollection<OrderLine> Lines => _lines;

        private Order() { }

        public Order(
            Customer customer,
            User estimatedBy,
            DateTime commitmentDate,
            bool materialsInStock,
            int estimatedMinutes,
            DateTime estimatedAt,
            decimal discount = 0m)
        {
            Customer = customer;
            EstimatedBy = estimatedBy;
            CommitmentDate = commitmentDate;
            MaterialsInStock = materialsInStock;
            EstimatedMinutes = estimatedMinutes;
            EstimatedAt = estimatedAt;
            Discount = discount;
            Status = OrderStatus.Queued;
        }

        public OrderLine AddLine(
            GarmentType garmentType,
            Design design,
            int quantity,
            decimal unitPrice,
            string embroideryDescription,
            decimal widthCm,
            decimal heightCm,
            string? technicalNotes = null)
        {
            var line = new OrderLine(
                this,
                garmentType,
                design,
                quantity,
                unitPrice,
                embroideryDescription,
                widthCm,
                heightCm,
                technicalNotes);

            _lines.Add(line);
            return line;
        }

        public Payment AddPayment(decimal amount, PaymentMethod method, DateTime paidAt)
        {
            var payment = new Payment(this, amount, method, paidAt);
            _payments.Add(payment);
            return payment;
        }

        public decimal CalculateTotal()
        {
            return _lines.Sum(line => line.CalculateTotal()) - Discount;
        }

        public decimal CalculateBalance()
        {
            return CalculateTotal() - _payments.Sum(p => p.Amount);
        }
    }
}
