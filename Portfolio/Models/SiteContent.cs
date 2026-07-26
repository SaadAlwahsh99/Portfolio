using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class SiteContent
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string SectionKey { get; set; } = string.Empty;   // e.g. "hero.name", "about.card1.title"

        [StringLength(5000)]
        public string ContentValue { get; set; } = string.Empty;

        // "text" | "image" | "url" | "emoji"
        [StringLength(20)]
        public string ContentType { get; set; } = "text";

        [StringLength(120)]
        public string DisplayLabel { get; set; } = string.Empty;  // Human-readable label for admin form

        [StringLength(30)]
        public string GroupName { get; set; } = string.Empty;     // e.g. "hero", "about", "skills", "contact"

        public int DisplayOrder { get; set; } = 0;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
