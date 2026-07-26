using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(50, ErrorMessage = "Category name cannot exceed 50 characters.")]
        public string Name { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty;

        public int DisplayOrder { get; set; } = 0;

        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
