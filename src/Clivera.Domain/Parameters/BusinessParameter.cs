namespace Clivera.Domain.Parameters
{
    public class BusinessParameter
    {
        public int Id { get; private set; }
        public string Key { get; private set; } = string.Empty;
        public decimal? Value { get; private set; }
        public string Unit { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;

        private BusinessParameter() { }

        public BusinessParameter(string key, string unit, string description, decimal? value = null)
        {
            Key = key;
            Unit = unit;
            Description = description;
            Value = value;
        }
    }
}
