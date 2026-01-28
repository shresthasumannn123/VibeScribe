using SQLite;

namespace VibeScribe.Models
{
    public class Tag
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; } // Custom or Pre-built category name
        public bool IsPreBuilt { get; set; }
    }
}
