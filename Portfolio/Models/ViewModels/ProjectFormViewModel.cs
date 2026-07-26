using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.ViewModels
{
    public class ProjectFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a category.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Display(Name = "Existing Image URL")]
        public string? ExistingImageUrl { get; set; }

        [Display(Name = "Image File Upload")]
        public IFormFile? ImageFile { get; set; }

        [Display(Name = "Image URL (if not uploading a file)")]
        public string? ImageUrlInput { get; set; }

        [Display(Name = "Tech Stack Tags (comma separated)")]
        public string TechStack { get; set; } = string.Empty;

        [Display(Name = "Detailed Project Description (Long)")]
        [StringLength(8000)]
        public string LongDescription { get; set; } = string.Empty;

        [Display(Name = "External Project Link")]
        public string ExternalUrl { get; set; } = string.Empty;

        [Display(Name = "Feature on Public Portfolio")]
        public bool IsFeatured { get; set; } = true;

        [Display(Name = "Project Gallery Images (Upload multiple)")]
        public List<IFormFile>? GalleryFiles { get; set; }

        public List<ProjectImage> ExistingGalleryImages { get; set; } = new();

        public List<int>? DeleteImageIds { get; set; }

        public IEnumerable<SelectListItem> CategoryOptions { get; set; } = new List<SelectListItem>();
    }
}
