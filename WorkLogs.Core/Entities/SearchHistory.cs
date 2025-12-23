using System;

namespace WorkLogs.Core.Entities
{
    /// <summary>
    /// Search history for saved searches
    /// </summary>
    public class SearchHistory
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string SearchQuery { get; set; }
        public string SearchFilters { get; set; } // JSON with filters (date range, category, etc.)
        public string SearchName { get; set; } // Optional name for saved search
        public bool IsSaved { get; set; } = false;
        
        // Navigation properties
        public User User { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int AccessCount { get; set; } = 1; // Track usage
    }
}
