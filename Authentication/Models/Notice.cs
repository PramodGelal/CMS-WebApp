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

        // Who last edited it
        public string? UpdatedByUserId { get; set; }
        public IdentityUser? UpdatedBy { get; set; }

        // Timestamps
        public DateOnly CreatedAt { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public DateOnly? UpdatedAt { get; set; }
        public DateOnly? ExpiresAt { get; set; }
        public string? Category { get; set; }

        // Control visibility
        public bool IsActive { get; set; } = true;
    }
}