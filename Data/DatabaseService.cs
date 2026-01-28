using SQLite;
using VibeScribe.Models;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace VibeScribe.Data
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        private async Task Init()
        {
            if (_database != null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "VibeScribe.db3");
            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<Mood>();
            await _database.CreateTableAsync<Tag>();
            await _database.CreateTableAsync<JournalEntry>();

            await SeedData();
        }

        private async Task SeedData()
        {
            var moodCount = await _database.Table<Mood>().CountAsync();
            if (moodCount == 0)
            {
                var moods = new List<Mood>
                {
                    new Mood { Name = "Happy", Type = "Positive", Emoji = "😊" },
                    new Mood { Name = "Excited", Type = "Positive", Emoji = "🤩" },
                    new Mood { Name = "Relaxed", Type = "Positive", Emoji = "😌" },
                    new Mood { Name = "Grateful", Type = "Positive", Emoji = "🙏" },
                    new Mood { Name = "Confident", Type = "Positive", Emoji = "😎" },
                    
                    new Mood { Name = "Calm", Type = "Neutral", Emoji = "😐" },
                    new Mood { Name = "Thoughtful", Type = "Neutral", Emoji = "🤔" },
                    new Mood { Name = "Curious", Type = "Neutral", Emoji = "🧐" },
                    new Mood { Name = "Nostalgic", Type = "Neutral", Emoji = "🥺" },
                    new Mood { Name = "Bored", Type = "Neutral", Emoji = "🥱" },
                    
                    new Mood { Name = "Sad", Type = "Negative", Emoji = "😔" },
                    new Mood { Name = "Angry", Type = "Negative", Emoji = "😠" },
                    new Mood { Name = "Stressed", Type = "Negative", Emoji = "😫" },
                    new Mood { Name = "Lonely", Type = "Negative", Emoji = "😞" },
                    new Mood { Name = "Anxious", Type = "Negative", Emoji = "😰" }
                };
                await _database.InsertAllAsync(moods);
            }

            var tagCount = await _database.Table<Tag>().CountAsync();
            if (tagCount == 0)
            {
                var tags = new List<string>
                {
                    "Work", "Career", "Studies", "Family", "Friends", "Relationships",
                    "Health", "Fitness", "Personal Growth", "Self-care", "Hobbies", "Travel",
                    "Nature", "Finance", "Spirituality", "Birthday", "Holiday", "Vacation",
                    "Celebration", "Exercise", "Reading", "Writing", "Cooking", "Meditation",
                    "Yoga", "Music", "Shopping", "Parenting", "Projects", "Planning", "Reflection"
                };

                var tagObjects = tags.Select(t => new Tag { Name = t, Category = "General", IsPreBuilt = true }).ToList();
                await _database.InsertAllAsync(tagObjects);
            }
        }

        // Moods
        public async Task<List<Mood>> GetMoodsAsync()
        {
            await Init();
            return await _database.Table<Mood>().ToListAsync();
        }

        public async Task<Mood> GetMoodAsync(int id)
        {
            await Init();
            return await _database.Table<Mood>().Where(m => m.Id == id).FirstOrDefaultAsync();
        }

        // Tags
        public async Task<List<Tag>> GetTagsAsync()
        {
            await Init();
            return await _database.Table<Tag>().ToListAsync();
        }

        public async Task SaveTagAsync(Tag tag)
        {
            await Init();
            if (tag.Id != 0)
                await _database.UpdateAsync(tag);
            else
                await _database.InsertAsync(tag);
        }

        // Entries
        public async Task<List<JournalEntry>> GetEntriesAsync()
        {
            await Init();
            var entries = await _database.Table<JournalEntry>().OrderByDescending(e => e.Date).ToListAsync();
            // Populate related data manually since SQLite-net-pcl doesn't do deep fetch
            foreach (var entry in entries)
            {
                await PopulateEntryDetails(entry);
            }
            return entries;
        }

        public async Task<JournalEntry> GetEntryAsync(int id)
        {
            await Init();
            var entry = await _database.Table<JournalEntry>().Where(e => e.Id == id).FirstOrDefaultAsync();
            if (entry != null)
            {
                await PopulateEntryDetails(entry);
            }
            return entry;
        }

        public async Task<JournalEntry> GetEntryByDateAsync(DateTime date)
        {
            await Init();
            // SQLite stores dates as ticks or strings usually, exact match might be tricky with time components.
            // We'll store Date as Date component only (midnight).
            var targetDate = date.Date;
            // This query might need adjustment depending on how SQLite stores DateTime. 
            // Usually it's ticks. 
            // Let's filter in memory if needed or rely on exact match if we ensure we save as Date.
            var entries = await _database.Table<JournalEntry>().ToListAsync();
            var entry = entries.FirstOrDefault(e => e.Date.Date == targetDate);
            
            if (entry != null)
            {
                await PopulateEntryDetails(entry);
            }
            return entry;
        }

        public async Task SaveEntryAsync(JournalEntry entry)
        {
            await Init();
            if (entry.Id != 0)
            {
                entry.UpdatedAt = DateTime.Now;
                await _database.UpdateAsync(entry);
            }
            else
            {
                entry.CreatedAt = DateTime.Now;
                entry.UpdatedAt = DateTime.Now;
                await _database.InsertAsync(entry);
            }
        }

        public async Task DeleteEntryAsync(JournalEntry entry)
        {
            await Init();
            await _database.DeleteAsync(entry);
        }

        private async Task PopulateEntryDetails(JournalEntry entry)
        {
            if (entry.PrimaryMoodId != 0)
            {
                entry.PrimaryMood = await _database.FindWithQueryAsync<Mood>("SELECT * FROM Mood WHERE Id = ?", entry.PrimaryMoodId);
            }

            if (!string.IsNullOrEmpty(entry.SecondaryMoodIds))
            {
                var ids = entry.SecondaryMoodIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
                if (ids.Any())
                {
                    // Simple loop for now, optimization possible
                    entry.SecondaryMoods = new List<Mood>();
                    foreach (var id in ids)
                    {
                        var m = await _database.FindWithQueryAsync<Mood>("SELECT * FROM Mood WHERE Id = ?", id);
                        if (m != null) entry.SecondaryMoods.Add(m);
                    }
                }
            }

            if (!string.IsNullOrEmpty(entry.TagIds))
            {
                var ids = entry.TagIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
                if (ids.Any())
                {
                    entry.Tags = new List<Tag>();
                    foreach (var id in ids)
                    {
                        var t = await _database.FindWithQueryAsync<Tag>("SELECT * FROM Tag WHERE Id = ?", id);
                        if (t != null) entry.Tags.Add(t);
                    }
                }
            }
        }
    }
}
