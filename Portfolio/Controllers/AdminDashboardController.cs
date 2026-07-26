using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models.ViewModels;

namespace Portfolio.Controllers
{
    [Authorize]
    [Route("Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        [HttpGet("Dashboard")]
        public async Task<IActionResult> Index()
        {
            var totalProjects = await _context.Projects.CountAsync();
            var totalCategories = await _context.Categories.CountAsync();
            var totalMessages = await _context.ContactMessages.CountAsync();
            var unreadMessages = await _context.ContactMessages.CountAsync(m => !m.IsRead);

            var recentProjects = await _context.Projects
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .ToListAsync();

            var recentMessages = await _context.ContactMessages
                .OrderByDescending(m => m.SubmittedAt)
                .Take(5)
                .ToListAsync();

            var viewModel = new DashboardViewModel
            {
                TotalProjects = totalProjects,
                TotalCategories = totalCategories,
                TotalMessages = totalMessages,
                UnreadMessages = unreadMessages,
                RecentProjects = recentProjects,
                RecentMessages = recentMessages
            };

            return View(viewModel);
        }
    }
}
