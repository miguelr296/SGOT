namespace Clivera.Domain.Designs
{
    public class Design
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public int? StitchCount { get; private set; }
        public string? ImagePath { get; private set; }
        public string? FileName { get; private set; }
        public string? FileExtension { get; private set; }
        public string? FilePath { get; private set; }

        private Design() { }

        public Design(string name)
        {
            Name = name;
        }
    }
}
