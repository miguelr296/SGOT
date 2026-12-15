namespace Clivera.Domain.Catalog
{
    public class GarmentType
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }

        private GarmentType() { }

        public GarmentType(string name, string? description = null)
        {
            Name = name;
            Description = description;
        }
    }
}
