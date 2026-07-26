namespace Portfolio.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProjects { get; set; }
        public int TotalCategories { get; set; }
        public int TotalMessages { get; set; }
        public int UnreadMessages { get; set; }
        public List<Project> RecentProjects { get; set; } = new List<Project>();
        public List<ContactMessage> RecentMessages { get; set; } = new List<ContactMessage>();
    }
}
