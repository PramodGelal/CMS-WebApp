// Notice Model
using Microsoft.AspNetCore.Identity;

namespace Authentication.Models
{
    public class Notice
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }

        // Who posted it
        public string? CreatedByUserId { get; set; }
        public IdentityUser? CreatedBy { get; set; }

        // When it was posted
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ExpiresAt { get; set; }   
        public string? Category { get; set; }       // e.g. "General", "Urgent"

        // Control visibility
        public bool IsActive { get; set; } = true;
    }
}