using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Controllers
{
    [Authorize]
    [Route("Admin/Content")]
    public class AdminSiteContentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AdminSiteContentController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(string tab = "hero")
        {
            var contentList = await _context.SiteContents
                .OrderBy(s => s.GroupName)
                .ThenBy(s => s.DisplayOrder)
                .ToListAsync();

            ViewData["ActiveTab"] = tab;
            return View(contentList);
        }

        [HttpPost("Save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Dictionary<string, string> fields, IFormFile? photoFile, IFormFile? cvFile, string returnTab = "hero")
        {
            // Handle profile photo file upload
            if (photoFile != null && photoFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profile");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string fileName = "profile_photo" + Path.GetExtension(photoFile.FileName);
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                    await photoFile.CopyToAsync(stream);

                fields["hero.photo"] = "/uploads/profile/" + fileName;
            }

            // Handle CV file upload
            if (cvFile != null && cvFile.Length > 0)
            {
                string cvFolder = Path.Combine(_environment.WebRootPath, "uploads", "cv");
                if (!Directory.Exists(cvFolder))
                    Directory.CreateDirectory(cvFolder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(cvFile.FileName);
                string filePath = Path.Combine(cvFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                    await cvFile.CopyToAsync(stream);

                fields["hero.cv_filepath"] = "/uploads/cv/" + fileName;
                fields["hero.cv_filename"] = cvFile.FileName;
            }

            // Update all provided fields; auto-create visibility entries if missing
            foreach (var kvp in fields)
            {
                var existing = await _context.SiteContents.FirstOrDefaultAsync(s => s.SectionKey == kvp.Key);
                if (existing != null)
                {
                    existing.ContentValue = kvp.Value ?? string.Empty;
                    existing.UpdatedAt = DateTime.UtcNow;
                    _context.Update(existing);
                }
                else
                {
                    // Create dynamic content row on first save if it doesn't exist in DB
                    var parts = kvp.Key.Split('.');
                    var groupName = parts.FirstOrDefault() ?? "general";
                    var fieldName = parts.LastOrDefault() ?? "value";
                    _context.SiteContents.Add(new SiteContent
                    {
                        SectionKey = kvp.Key,
                        ContentValue = kvp.Value ?? string.Empty,
                        ContentType = kvp.Key.Contains("icon") ? "emoji" : "text",
                        DisplayLabel = $"{char.ToUpper(groupName[0])}{groupName.Substring(1)} {char.ToUpper(fieldName[0])}{fieldName.Substring(1)}",
                        GroupName = groupName,
                        DisplayOrder = 900
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "✅ Site content updated successfully!";
            return RedirectToAction(nameof(Index), new { tab = returnTab });
        }

        // Reset a single field to its default value
        [HttpPost("ResetField")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetField(string key, string returnTab = "hero")
        {
            var item = await _context.SiteContents.FirstOrDefaultAsync(s => s.SectionKey == key);
            if (item != null)
            {
                item.ContentValue = string.Empty;
                item.UpdatedAt = DateTime.UtcNow;
                _context.Update(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Field '{item.DisplayLabel}' has been cleared.";
            }

            return RedirectToAction(nameof(Index), new { tab = returnTab });
        }

        // ─── ABOUT CARDS ───────────────────────────────────────────────

        [HttpPost("AddCard")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCard()
        {
            var existingTitles = await _context.SiteContents
                .Where(s => s.SectionKey.StartsWith("about.card") && s.SectionKey.EndsWith(".title"))
                .ToListAsync();

            int nextNum = 1;
            if (existingTitles.Any())
            {
                var nums = existingTitles
                    .Select(s => s.SectionKey.Replace("about.card", "").Replace(".title", ""))
                    .Select(n => int.TryParse(n, out int num) ? num : 0)
                    .Where(n => n > 0);
                nextNum = nums.Any() ? nums.Max() + 1 : 1;
            }

            int baseOrder = 100 + nextNum * 4;
            _context.SiteContents.AddRange(new[]
            {
                new SiteContent { SectionKey = $"about.card{nextNum}.visible", ContentValue = "true",  ContentType = "text",  DisplayLabel = $"Card {nextNum} — Visible",      GroupName = "about", DisplayOrder = baseOrder },
                new SiteContent { SectionKey = $"about.card{nextNum}.icon",    ContentValue = "⭐",    ContentType = "emoji", DisplayLabel = $"Card {nextNum} — Icon Emoji",  GroupName = "about", DisplayOrder = baseOrder + 1 },
                new SiteContent { SectionKey = $"about.card{nextNum}.title",   ContentValue = $"New Section {nextNum}", ContentType = "text", DisplayLabel = $"Card {nextNum} — Title", GroupName = "about", DisplayOrder = baseOrder + 2 },
                new SiteContent { SectionKey = $"about.card{nextNum}.desc",    ContentValue = "Describe this expertise area here.", ContentType = "text", DisplayLabel = $"Card {nextNum} — Description", GroupName = "about", DisplayOrder = baseOrder + 3 }
            });
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"✅ About card #{nextNum} added — edit its content below.";
            return RedirectToAction(nameof(Index), new { tab = "about" });
        }

        [HttpPost("DeleteCard")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCard(int cardNum)
        {
            var toDelete = await _context.SiteContents
                .Where(s => s.SectionKey.StartsWith($"about.card{cardNum}."))
                .ToListAsync();
            _context.SiteContents.RemoveRange(toDelete);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Card #{cardNum} removed.";
            return RedirectToAction(nameof(Index), new { tab = "about" });
        }

        // ─── SKILLS ────────────────────────────────────────────────────

        [HttpPost("AddSkill")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSkill()
        {
            var existingNames = await _context.SiteContents
                .Where(s => s.SectionKey.StartsWith("skills.") && s.SectionKey.EndsWith(".name"))
                .ToListAsync();

            int nextNum = 1;
            if (existingNames.Any())
            {
                var nums = existingNames
                    .Select(s => s.SectionKey.Replace("skills.", "").Replace(".name", ""))
                    .Select(n => int.TryParse(n, out int num) ? num : 0)
                    .Where(n => n > 0);
                nextNum = nums.Any() ? nums.Max() + 1 : 1;
            }

            int baseOrder = 100 + nextNum * 4;
            _context.SiteContents.AddRange(new[]
            {
                new SiteContent { SectionKey = $"skills.{nextNum}.visible", ContentValue = "true",  ContentType = "text",  DisplayLabel = $"Skill {nextNum} — Visible",      GroupName = "skills", DisplayOrder = baseOrder },
                new SiteContent { SectionKey = $"skills.{nextNum}.icon",    ContentValue = "💡",    ContentType = "emoji", DisplayLabel = $"Skill {nextNum} — Icon",         GroupName = "skills", DisplayOrder = baseOrder + 1 },
                new SiteContent { SectionKey = $"skills.{nextNum}.name",    ContentValue = $"New Skill {nextNum}", ContentType = "text", DisplayLabel = $"Skill {nextNum} — Name", GroupName = "skills", DisplayOrder = baseOrder + 2 },
                new SiteContent { SectionKey = $"skills.{nextNum}.desc",    ContentValue = "Short description",   ContentType = "text", DisplayLabel = $"Skill {nextNum} — Description", GroupName = "skills", DisplayOrder = baseOrder + 3 }
            });
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"✅ Skill #{nextNum} added!";
            return RedirectToAction(nameof(Index), new { tab = "skills" });
        }

        [HttpPost("DeleteSkill")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSkill(int skillNum)
        {
            var toDelete = await _context.SiteContents
                .Where(s => s.SectionKey.StartsWith($"skills.{skillNum}."))
                .ToListAsync();
            _context.SiteContents.RemoveRange(toDelete);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Skill #{skillNum} removed.";
            return RedirectToAction(nameof(Index), new { tab = "skills" });
        }
    }
}
