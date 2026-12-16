using Clivera.Domain.Catalog;
using Clivera.Domain.Designs;

namespace Clivera.Domain.Orders
{
    public class OrderLine
    {
        public int Id { get; private set; }
        public int OrderId { get; private set; }
        public Order Order { get; private set; } = null!;
        public int GarmentTypeId { get; private set; }
        public GarmentType GarmentType { get; private set; } = null!;
        public int DesignId { get; private set; }
        public Design Design { get; private set; } = null!;
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public string EmbroideryDescription { get; private set; } = string.Empty;
        public decimal WidthCm { get; private set; }
        public decimal HeightCm { get; private set; }
        public string? TechnicalNotes { get; private set; }

        private OrderLine() { }

        internal OrderLine(
            Order order,
            GarmentType garmentType,
            Design design,
            int quantity,
            decimal unitPrice,
            string embroideryDescription,
            decimal widthCm,
            decimal heightCm,
            string? technicalNotes = null)
        {
            Order = order;
            GarmentType = garmentType;
            Design = design;
            Quantity = quantity;
            UnitPrice = unitPrice;
            EmbroideryDescription = embroideryDescription;
            WidthCm = widthCm;
            HeightCm = heightCm;
            TechnicalNotes = technicalNotes;
        }

        public decimal CalculateTotal()
        {
            return Quantity * UnitPrice;
        }
    }
}
