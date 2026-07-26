using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Project title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
        public string Description { get; set; } = string.Empty;

        [StringLength(8000, ErrorMessage = "Detailed description cannot exceed 8000 characters.")]
        [Display(Name = "Detailed Project Description")]
        public string LongDescription { get; set; } = string.Empty;

        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        [Display(Name = "Image URL or Upload")]
        public string ImageUrl { get; set; } = string.Empty;

        [Display(Name = "Tech Stack Tags (comma separated)")]
        public string TechStack { get; set; } = string.Empty; // e.g., "Python, Power BI, SQL"

        [Display(Name = "External Link")]
        public string ExternalUrl { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsFeatured { get; set; } = false;

        public List<ProjectImage> GalleryImages { get; set; } = new();
    }
}
