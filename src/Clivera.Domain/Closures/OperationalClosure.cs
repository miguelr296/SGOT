using Clivera.Domain.Orders;

namespace Clivera.Domain.Closures
{
    public class OperationalClosure
    {
        public int Id { get; private set; }
        public int OrderId { get; private set; }
        public Order Order { get; private set; } = null!;
        public DateTime ClosedAt { get; private set; }
        public int EstimatedMinutes { get; private set; }
        public int ActualMinutes { get; private set; }
        public int DelayMinutes { get; private set; }
        public decimal DeviationPercentage { get; private set; }
        public string? Notes { get; private set; }

        private OperationalClosure() { }

        public OperationalClosure(
            Order order,
            DateTime closedAt,
            int estimatedMinutes,
            int actualMinutes,
            string? notes = null)
        {
            if (estimatedMinutes <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(estimatedMinutes), "Estimated minutes must be greater than zero.");
            }

            Order = order;
            ClosedAt = closedAt;
            EstimatedMinutes = estimatedMinutes;
            ActualMinutes = actualMinutes;
            DelayMinutes = actualMinutes - estimatedMinutes;
            DeviationPercentage = Math.Round((decimal)DelayMinutes / estimatedMinutes * 100m, 2);
            Notes = notes;
        }
    }
}