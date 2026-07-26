using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;
using Portfolio.Models.ViewModels;
using System.Text;

namespace Portfolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();

            var projects = await _context.Projects
                .Include(p => p.Category)
                .OrderByDescending(p => p.IsFeatured)
                .ThenByDescending(p => p.CreatedAt)
                .ToListAsync();

            var contentList = await _context.SiteContents.ToListAsync();
            var contentDict = contentList.ToDictionary(c => c.SectionKey, c => c.ContentValue);

            var model = new HomeViewModel
            {
                Categories = categories,
                Projects = projects,
                NewMessage = new ContactMessage(),
                Content = contentDict
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitContact([Bind("SenderName,SenderEmail,Subject,Message")] ContactMessage contact)
        {
            if (ModelState.IsValid)
            {
                contact.SubmittedAt = DateTime.UtcNow;
                contact.IsRead = false;
                _context.ContactMessages.Add(contact);
                await _context.SaveChangesAsync();

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = true, message = "Thank you! Your message has been sent successfully." });

                TempData["SuccessMessage"] = "Thank you! Your message has been sent successfully.";
                return RedirectToAction(nameof(Index));
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = "Validation failed: " + string.Join(", ", errors) });
            }

            var allCategories = await _context.Categories.OrderBy(c => c.DisplayOrder).ToListAsync();
            var allProjects = await _context.Projects.Include(p => p.Category).OrderByDescending(p => p.CreatedAt).ToListAsync();
            var contentList = await _context.SiteContents.ToListAsync();

            return View("Index", new HomeViewModel
            {
                Categories = allCategories,
                Projects = allProjects,
                NewMessage = contact,
                Content = contentList.ToDictionary(c => c.SectionKey, c => c.ContentValue)
            });
        }

        [HttpGet]
        public async Task<IActionResult> DownloadCv()
        {
            var cvFilepathKey = await _context.SiteContents
                .FirstOrDefaultAsync(c => c.SectionKey == "hero.cv_filepath");

            var cvFilenameKey = await _context.SiteContents
                .FirstOrDefaultAsync(c => c.SectionKey == "hero.cv_filename");

            if (cvFilepathKey != null && !string.IsNullOrWhiteSpace(cvFilepathKey.ContentValue))
            {
                string relativePath = cvFilepathKey.ContentValue.TrimStart('/');
                string absolutePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath);

                if (System.IO.File.Exists(absolutePath))
                {
                    string downloadName = !string.IsNullOrWhiteSpace(cvFilenameKey?.ContentValue) 
                        ? cvFilenameKey.ContentValue 
                        : Path.GetFileName(absolutePath);

                    string contentType = "application/octet-stream";
                    if (downloadName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                        contentType = "application/pdf";
                    else if (downloadName.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
                        contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    else if (downloadName.EndsWith(".doc", StringComparison.OrdinalIgnoreCase))
                        contentType = "application/msword";

                    var fileBytes = await System.IO.File.ReadAllBytesAsync(absolutePath);
                    return File(fileBytes, contentType, downloadName);
                }
            }

            var cvContent = new StringBuilder();
            cvContent.AppendLine("=========================================================================");
            cvContent.AppendLine("           INFORMATION MANAGEMENT SPECIALIST & DATA ANALYST           ");
            cvContent.AppendLine("=========================================================================");
            cvContent.AppendLine("Email: contact@portfolio.domain | LinkedIn: linkedin.com/in/dataspecialist");
            cvContent.AppendLine();
            cvContent.AppendLine("PROFESSIONAL SUMMARY");
            cvContent.AppendLine("--------------------");
            cvContent.AppendLine("Senior Data Systems & Automation Specialist with extensive experience in designing");
            cvContent.AppendLine("enterprise data architectures, automated ETL pipelines, KoboToolbox integrations,");
            cvContent.AppendLine("Power BI executive dashboards, and digital marketing analytics solutions.");
            cvContent.AppendLine();
            cvContent.AppendLine("CORE TECHNICAL COMPETENCIES");
            cvContent.AppendLine("---------------------------");
            cvContent.AppendLine("• Data & Analytics: Python (Pandas, NumPy), R, SQL, Power BI, DAX");
            cvContent.AppendLine("• Systems & Pipelines: KoboToolbox API, PostgreSQL, SQLite, ASP.NET Core, Docker");
            cvContent.AppendLine("• Digital Analytics: Meta Graph API, Meta Ads Manager, Google Analytics 4");
            cvContent.AppendLine();
            cvContent.AppendLine("KEY PROJECTS");
            cvContent.AppendLine("------------");
            cvContent.AppendLine("1. Executive Business Intelligence Dashboard (Power BI & SQL)");
            cvContent.AppendLine("2. Automated KoboToolbox Field Data Pipeline (Python & REST API)");
            cvContent.AppendLine("3. Enterprise Information Management Portal (ASP.NET Core & C#)");
            cvContent.AppendLine("4. Meta Ads Campaign Performance & ROI Analytics (R & Meta Graph API)");
            cvContent.AppendLine();
            cvContent.AppendLine("=========================================================================");

            var bytes = Encoding.UTF8.GetBytes(cvContent.ToString());
            return File(bytes, "text/plain", "Information_Management_Specialist_CV.txt");
        }

        [HttpGet("Projects/Details/{id}")]
        public async Task<IActionResult> ProjectDetails(int id)
        {
            var project = await _context.Projects
                .Include(p => p.Category)
                .Include(p => p.GalleryImages)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }
    }
}
