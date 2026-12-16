namespace Clivera.Domain.Customers
{
    public class Customer
    {
        public int Id { get; private set; }
        public CustomerType Type { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? DocumentNumber { get; private set; }
        public string Phone { get; private set; } = string.Empty;

        private Customer() { }

        public Customer(CustomerType type, string name, string phone, string? documentNumber = null)
        {
            Type = type;
            Name = name;
            Phone = phone;
            DocumentNumber = documentNumber;
        }
    }
}
