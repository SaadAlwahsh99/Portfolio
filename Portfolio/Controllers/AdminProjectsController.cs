using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;
using Portfolio.Models.ViewModels;

namespace Portfolio.Controllers
{
    [Authorize]
    [Route("Admin/Projects")]
    public class AdminProjectsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AdminProjectsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var projects = await _context.Projects
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(projects);
        }

        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            var categories = await _context.Categories.OrderBy(c => c.DisplayOrder).ToListAsync();
            var viewModel = new ProjectFormViewModel
            {
                CategoryOptions = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
            };

            return View(viewModel);
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjectFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                string imageUrl = model.ImageUrlInput ?? string.Empty;

                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "projects");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.ImageFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(fileStream);
                    }

                    imageUrl = "/uploads/projects/" + uniqueFileName;
                }

                if (string.IsNullOrWhiteSpace(imageUrl))
                {
                    imageUrl = "https://images.unsplash.com/photo-1460925895917-afdab827c52f?auto=format&fit=crop&w=800&q=80";
                }

                var project = new Project
                {
                    Title = model.Title,
                    Description = model.Description,
                    LongDescription = model.LongDescription ?? string.Empty,
                    CategoryId = model.CategoryId,
                    ImageUrl = imageUrl,
                    TechStack = model.TechStack,
                    ExternalUrl = model.ExternalUrl,
                    IsFeatured = model.IsFeatured,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Projects.Add(project);
                await _context.SaveChangesAsync();

                // Save Gallery Images
                if (model.GalleryFiles != null && model.GalleryFiles.Count > 0)
                {
                    string galleryFolder = Path.Combine(_environment.WebRootPath, "uploads", "projects", "gallery");
                    if (!Directory.Exists(galleryFolder))
                    {
                        Directory.CreateDirectory(galleryFolder);
                    }

                    int order = 1;
                    foreach (var file in model.GalleryFiles)
                    {
                        if (file.Length > 0)
                        {
                            string uniqueName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(galleryFolder, uniqueName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            var projImage = new ProjectImage
                            {
                                ProjectId = project.Id,
                                ImageUrl = "/uploads/projects/gallery/" + uniqueName,
                                DisplayOrder = order++
                            };
                            _context.ProjectImages.Add(projImage);
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                TempData["SuccessMessage"] = "Project created successfully!";
                return RedirectToAction(nameof(Index));
            }

            var categories = await _context.Categories.OrderBy(c => c.DisplayOrder).ToListAsync();
            model.CategoryOptions = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            });

            return View(model);
        }

        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var project = await _context.Projects
                .Include(p => p.GalleryImages)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null)
            {
                return NotFound();
            }

            var categories = await _context.Categories.OrderBy(c => c.DisplayOrder).ToListAsync();
            var viewModel = new ProjectFormViewModel
            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                LongDescription = project.LongDescription,
                CategoryId = project.CategoryId,
                ExistingImageUrl = project.ImageUrl,
                ImageUrlInput = project.ImageUrl,
                TechStack = project.TechStack,
                ExternalUrl = project.ExternalUrl,
                IsFeatured = project.IsFeatured,
                ExistingGalleryImages = project.GalleryImages.OrderBy(i => i.DisplayOrder).ToList(),
                CategoryOptions = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
            };

            return View(viewModel);
        }

        [HttpPost("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProjectFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var project = await _context.Projects
                    .Include(p => p.GalleryImages)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (project == null)
                {
                    return NotFound();
                }

                string imageUrl = project.ImageUrl;

                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "projects");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.ImageFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(fileStream);
                    }

                    imageUrl = "/uploads/projects/" + uniqueFileName;
                }
                else if (!string.IsNullOrWhiteSpace(model.ImageUrlInput))
                {
                    imageUrl = model.ImageUrlInput;
                }

                // Delete selected gallery images
                if (model.DeleteImageIds != null && model.DeleteImageIds.Count > 0)
                {
                    var imagesToDelete = project.GalleryImages
                        .Where(i => model.DeleteImageIds.Contains(i.Id))
                        .ToList();

                    foreach (var img in imagesToDelete)
                    {
                        // Clean up file from disk
                        string absolutePath = Path.Combine(_environment.WebRootPath, img.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(absolutePath))
                        {
                            System.IO.File.Delete(absolutePath);
                        }
                        _context.ProjectImages.Remove(img);
                    }
                }

                // Add new gallery images
                if (model.GalleryFiles != null && model.GalleryFiles.Count > 0)
                {
                    string galleryFolder = Path.Combine(_environment.WebRootPath, "uploads", "projects", "gallery");
                    if (!Directory.Exists(galleryFolder))
                    {
                        Directory.CreateDirectory(galleryFolder);
                    }

                    int order = project.GalleryImages.Any() ? project.GalleryImages.Max(i => i.DisplayOrder) + 1 : 1;
                    foreach (var file in model.GalleryFiles)
                    {
                        if (file.Length > 0)
                        {
                            string uniqueName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(galleryFolder, uniqueName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            var projImage = new ProjectImage
                            {
                                ProjectId = project.Id,
                                ImageUrl = "/uploads/projects/gallery/" + uniqueName,
                                DisplayOrder = order++
                            };
                            _context.ProjectImages.Add(projImage);
                        }
                    }
                }

                project.Title = model.Title;
                project.Description = model.Description;
                project.LongDescription = model.LongDescription ?? string.Empty;
                project.CategoryId = model.CategoryId;
                project.ImageUrl = imageUrl;
                project.TechStack = model.TechStack;
                project.ExternalUrl = model.ExternalUrl;
                project.IsFeatured = model.IsFeatured;

                _context.Update(project);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Project updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            var categories = await _context.Categories.OrderBy(c => c.DisplayOrder).ToListAsync();
            model.CategoryOptions = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            });

            // Reload existing images in case of validation failure
            model.ExistingGalleryImages = await _context.ProjectImages
                .Where(i => i.ProjectId == id)
                .OrderBy(i => i.DisplayOrder)
                .ToListAsync();

            return View(model);
        }

        [HttpPost("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Project deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
