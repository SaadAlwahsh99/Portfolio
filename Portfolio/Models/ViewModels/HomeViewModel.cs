namespace Portfolio.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<Project> Projects { get; set; } = new List<Project>();
        public ContactMessage NewMessage { get; set; } = new ContactMessage();
        public Dictionary<string, string> Content { get; set; } = new Dictionary<string, string>();

        // Helper: safely get content with a fallback
        public string Get(string key, string fallback = "") =>
            Content.TryGetValue(key, out var val) ? val : fallback;
    }
}
