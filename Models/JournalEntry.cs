using SQLite;
using System;
using System.Collections.Generic;

namespace VibeScribe.Models
{
    public class JournalEntry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; } // Markdown
        public DateTime Date { get; set; } // The date of the entry (only one per day)
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Relationships stored as simple types for SQLite
        public int PrimaryMoodId { get; set; }
        public string SecondaryMoodIds { get; set; } // Comma separated IDs
        public string TagIds { get; set; } // Comma separated IDs
        
        [Ignore]
        public Mood PrimaryMood { get; set; }
        [Ignore]
        public List<Mood> SecondaryMoods { get; set; }
        [Ignore]
        public List<Tag> Tags { get; set; }
    }
}
