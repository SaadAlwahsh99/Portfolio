using Microsoft.EntityFrameworkCore;
using Portfolio.Models;

namespace Portfolio.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Project> Projects { get; set; } = null!;
        public DbSet<ContactMessage> ContactMessages { get; set; } = null!;
        public DbSet<AdminUser> AdminUsers { get; set; } = null!;
        public DbSet<SiteContent> SiteContents { get; set; } = null!;
        public DbSet<ProjectImage> ProjectImages { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(50);
                entity.Property(c => c.Slug).IsRequired().HasMaxLength(50);
            });

            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Title).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Description).IsRequired().HasMaxLength(2000);
                entity.Property(p => p.LongDescription).HasMaxLength(8000);
                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Projects)
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasMany(p => p.GalleryImages)
                      .WithOne(i => i.Project)
                      .HasForeignKey(i => i.ProjectId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ContactMessage>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.SenderName).IsRequired().HasMaxLength(100);
                entity.Property(m => m.SenderEmail).IsRequired().HasMaxLength(150);
            });

            modelBuilder.Entity<AdminUser>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
                entity.HasIndex(u => u.Username).IsUnique();
            });

            modelBuilder.Entity<SiteContent>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.SectionKey).IsRequired().HasMaxLength(100);
                entity.HasIndex(s => s.SectionKey).IsUnique();
                entity.Property(s => s.ContentValue).HasMaxLength(5000);
            });
        }
    }
}
