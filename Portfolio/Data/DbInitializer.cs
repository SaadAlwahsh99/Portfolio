using Microsoft.AspNetCore.Identity;
using Portfolio.Models;

namespace Portfolio.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Seed Categories
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Data Dashboards", Slug = "data-dashboards", DisplayOrder = 1 },
                    new Category { Name = "Data Analysis Scripts", Slug = "data-analysis-scripts", DisplayOrder = 2 },
                    new Category { Name = "Custom Systems", Slug = "custom-systems", DisplayOrder = 3 },
                    new Category { Name = "Digital Marketing", Slug = "digital-marketing", DisplayOrder = 4 }
                };
                context.Categories.AddRange(categories);
                context.SaveChanges();
            }

            // Seed Admin User
            if (!context.AdminUsers.Any())
            {
                var hasher = new PasswordHasher<AdminUser>();
                var admin = new AdminUser
                {
                    Username = "admin",
                    FullName = "Lead Information & Data Specialist",
                    CreatedAt = DateTime.UtcNow
                };
                admin.PasswordHash = hasher.HashPassword(admin, "Admin@123456");
                context.AdminUsers.Add(admin);
                context.SaveChanges();
            }

            // Seed Sample Projects
            if (!context.Projects.Any())
            {
                var dashboardsCat = context.Categories.FirstOrDefault(c => c.Slug == "data-dashboards");
                var scriptsCat = context.Categories.FirstOrDefault(c => c.Slug == "data-analysis-scripts");
                var systemsCat = context.Categories.FirstOrDefault(c => c.Slug == "custom-systems");
                var marketingCat = context.Categories.FirstOrDefault(c => c.Slug == "digital-marketing");

                var p1 = new Project
                {
                    Title = "Executive Business Intelligence Dashboard",
                    Description = "Interactive Power BI & SQL dashboard tracking enterprise KPIs, revenue forecasting, operational bottleneck metrics, and automated ETL pipelines.",
                    LongDescription = "This enterprise-grade business intelligence dashboard was built to resolve visual silos in executive reporting. By centralizing raw sales, finance, and operational databases into a clean star-schema SQL warehouse, we established a single source of truth.\n\n### Key Deliverables\n- **Automated Data Integration**: Programmed SQL Server Integration Services (SSIS) tasks to orchestrate daily imports from CRM and ERP platforms.\n- **Advanced Data Modeling**: Implemented key DAX measures for Year-over-Year revenue trends, dynamic rolling averages, and forecasting equations.\n- **Executive UI/UX**: Designed clean visual views matching corporate identity guidelines, optimized for speed and easy drill-down exploration.\n\n### Project Impact\nReduced executive report preparation time by 85% and discovered operational bottlenecks saving $12,000 in monthly logistics overhead.",
                    CategoryId = dashboardsCat?.Id ?? 1,
                    ImageUrl = "https://images.unsplash.com/photo-1551288049-bebda4e38f71?auto=format&fit=crop&w=800&q=80",
                    TechStack = "Power BI, SQL Server, DAX, Azure Data Factory",
                    ExternalUrl = "https://github.com",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    IsFeatured = true
                };

                var p2 = new Project
                {
                    Title = "Automated KoboToolbox Field Data Pipeline",
                    Description = "Python script collection for automated REST API polling of field survey data, JSON data cleaning, geo-tag validation, and automated PostgreSQL sync.",
                    LongDescription = "Designed for an international non-profit entity, this project automates the retrieval and sanitisation of remote survey responses submitted via KoboToolbox.\n\n### Implementation Details\n- **API Integration**: Python scripts run on cron-schedules using Docker, requesting raw JSON responses from the Kobo REST API.\n- **Data Wrangling**: Utilized Pandas to parse nested JSON surveys, normalize geographic coordinates, and perform validation checks on respondent identifiers.\n- **Secure Sync**: Updates PostgreSQL relational tables dynamically, preserving audit tracks and generating error flags for malformed inputs.\n\n### Project Impact\nEliminated manual Excel imports, ensuring daily dashboard updates for field officers and completely eliminating coordinate classification errors.",
                    CategoryId = scriptsCat?.Id ?? 2,
                    ImageUrl = "https://images.unsplash.com/photo-1526374965328-7f61d4dc18c5?auto=format&fit=crop&w=800&q=80",
                    TechStack = "Python, KoboToolbox API, Pandas, PostgreSQL, Docker",
                    ExternalUrl = "https://github.com",
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    IsFeatured = true
                };

                var p3 = new Project
                {
                    Title = "Enterprise Information Management Portal",
                    Description = "Full-stack web application designed for centralizing organizational data assets, role-based access control, automated reporting, and audit logs.",
                    LongDescription = "A custom portal built in ASP.NET Core for internal teams to register, describe, and discover data assets across department silos. Prior to this, metadata was stored in ad-hoc shared spreadsheets.\n\n### Technical Architecture\n- **Backend**: Built on .NET 8 Web MVC using Entity Framework Core and SQLite.\n- **Security**: Implemented custom Cookie Authentication with precise role-based policies (Admins, Data Stewards, General Users).\n- **Audit Log**: Programmed an automatic DB trigger to record every creation, modification, or deletion of asset records.\n\n### Project Impact\nCreated a unified metadata repository covering over 300 datasets, improving team collaboration and helping satisfy security compliance regulations.",
                    CategoryId = systemsCat?.Id ?? 3,
                    ImageUrl = "https://images.unsplash.com/photo-1460925895917-afdab827c52f?auto=format&fit=crop&w=800&q=80",
                    TechStack = "ASP.NET Core, C#, EF Core, SQLite, Bootstrap",
                    ExternalUrl = "https://github.com",
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    IsFeatured = true
                };

                var p4 = new Project
                {
                    Title = "Meta Ads Campaign Performance & ROI Analytics",
                    Description = "Custom R & Meta Graph API pipeline analyzing Facebook/Instagram ad spend efficiency, CTR conversion funnels, and predictive customer acquisition cost.",
                    LongDescription = "This analytics pipeline retrieves raw campaign logs from the Facebook Marketing API to evaluate multi-touch attribution and real-time return on ad spend (ROAS).\n\n### Engineering Process\n- **Extraction**: Connected R scripts to Meta Ads Graph API endpoints to request detailed campaign logs, click-through rates, and demographic distributions.\n- **Modeling**: Evaluated conversion funnels using regression techniques to isolate spend optimization vectors.\n- **Reporting**: Automated generating daily markdown reports that are emailed to decision makers using parameterized reports.\n\n### Project Impact\nAttributed click leakage to specific target sets, allowing budget reallocation that improved total campaign return on investment by 22%.",
                    CategoryId = marketingCat?.Id ?? 4,
                    ImageUrl = "https://images.unsplash.com/photo-1533750349088-cd871a92f312?auto=format&fit=crop&w=800&q=80",
                    TechStack = "Meta Ads API, R, ggplot2, Google Analytics 4, Python",
                    ExternalUrl = "https://github.com",
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    IsFeatured = true
                };

                context.Projects.AddRange(p1, p2, p3, p4);
                context.SaveChanges();

                // Seed some project images
                context.ProjectImages.AddRange(new List<ProjectImage>
                {
                    new ProjectImage { ProjectId = p1.Id, ImageUrl = "https://images.unsplash.com/photo-1551836022-d5d88e9218df?auto=format&fit=crop&w=800&q=80", DisplayOrder = 1 },
                    new ProjectImage { ProjectId = p1.Id, ImageUrl = "https://images.unsplash.com/photo-1543269865-cbf427effbad?auto=format&fit=crop&w=800&q=80", DisplayOrder = 2 },
                    new ProjectImage { ProjectId = p2.Id, ImageUrl = "https://images.unsplash.com/photo-1516321318423-f06f85e504b3?auto=format&fit=crop&w=800&q=80", DisplayOrder = 1 },
                    new ProjectImage { ProjectId = p3.Id, ImageUrl = "https://images.unsplash.com/photo-1531403009284-440f080d1e12?auto=format&fit=crop&w=800&q=80", DisplayOrder = 1 }
                });
                context.SaveChanges();
            }

            // Seed Sample Message
            if (!context.ContactMessages.Any())
            {
                context.ContactMessages.Add(new ContactMessage { SenderName = "Sarah Jenkins", SenderEmail = "sarah.j@example.com", Subject = "Data Systems Consultation Request", Message = "Hello! We are looking for an Information Management Specialist to optimize our data pipeline and build automated BI dashboards. Let's connect!", SubmittedAt = DateTime.UtcNow.AddHours(-12), IsRead = false });
                context.SaveChanges();
            }

            // Seed Site Content (all editable fields)
            if (!context.SiteContents.Any())
            {
                var contents = new List<SiteContent>
                {
                    // Brand Logo Section
                    new SiteContent { SectionKey = "brand.logo_icon", ContentValue = "DS", ContentType = "emoji", DisplayLabel = "Logo Icon Text/Emoji", GroupName = "brand", DisplayOrder = 1 },
                    new SiteContent { SectionKey = "brand.logo_text", ContentValue = "DataSpecialist.io", ContentType = "text", DisplayLabel = "Logo Brand Text", GroupName = "brand", DisplayOrder = 2 },

                    // Color Theme + Background
                    new SiteContent { SectionKey = "theme.active", ContentValue = "cyber-teal",  ContentType = "text", DisplayLabel = "Active Color Theme",    GroupName = "theme", DisplayOrder = 1 },
                    new SiteContent { SectionKey = "theme.bg",     ContentValue = "deep-space",  ContentType = "text", DisplayLabel = "Active Background Style", GroupName = "theme", DisplayOrder = 2 },

                    // Hero Section
                    new SiteContent { SectionKey = "hero.badge", ContentValue = "Available for Consulting & Enterprise Solutions", ContentType = "text", DisplayLabel = "Availability Badge Text", GroupName = "hero", DisplayOrder = 1 },
                    new SiteContent { SectionKey = "hero.name", ContentValue = "Your Name", ContentType = "text", DisplayLabel = "Your Full Name", GroupName = "hero", DisplayOrder = 2 },
                    new SiteContent { SectionKey = "hero.title", ContentValue = "Information Management Specialist & Data Analyst", ContentType = "text", DisplayLabel = "Professional Title", GroupName = "hero", DisplayOrder = 3 },
                    new SiteContent { SectionKey = "hero.intro", ContentValue = "Architecting end-to-end data systems, automated ETL pipelines, KoboToolbox field integrations, and executive Power BI dashboards to empower data-driven decision making.", ContentType = "text", DisplayLabel = "Hero Introduction Paragraph", GroupName = "hero", DisplayOrder = 4 },
                    new SiteContent { SectionKey = "hero.photo", ContentValue = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?auto=format&fit=crop&w=600&q=80", ContentType = "image", DisplayLabel = "Profile Photo (URL or Upload)", GroupName = "hero", DisplayOrder = 5 },
                    new SiteContent { SectionKey = "hero.cv_filename", ContentValue = "Information_Management_Specialist_CV.txt", ContentType = "text", DisplayLabel = "CV Download Filename", GroupName = "hero", DisplayOrder = 6 },
                    new SiteContent { SectionKey = "hero.cv_filepath", ContentValue = "", ContentType = "text", DisplayLabel = "CV Filepath (will populate when uploaded)", GroupName = "hero", DisplayOrder = 7 },

                    // About Section
                    new SiteContent { SectionKey = "about.section_subtitle", ContentValue = "Core Capabilities", ContentType = "text", DisplayLabel = "Section Label (small cap text)", GroupName = "about", DisplayOrder = 1 },
                    new SiteContent { SectionKey = "about.section_title", ContentValue = "Architecting Enterprise Data & Automation", ContentType = "text", DisplayLabel = "Section Heading", GroupName = "about", DisplayOrder = 2 },
                    new SiteContent { SectionKey = "about.card1.icon", ContentValue = "📊", ContentType = "emoji", DisplayLabel = "Card 1 — Icon Emoji", GroupName = "about", DisplayOrder = 3 },
                    new SiteContent { SectionKey = "about.card1.title", ContentValue = "Data Systems & Architecture", ContentType = "text", DisplayLabel = "Card 1 — Title", GroupName = "about", DisplayOrder = 4 },
                    new SiteContent { SectionKey = "about.card1.desc", ContentValue = "Designing scalable relational databases, data warehouses, and secure information governance structures tailored for enterprise business operations and non-profit field collection.", ContentType = "text", DisplayLabel = "Card 1 — Description", GroupName = "about", DisplayOrder = 5 },
                    new SiteContent { SectionKey = "about.card2.icon", ContentValue = "⚡", ContentType = "emoji", DisplayLabel = "Card 2 — Icon Emoji", GroupName = "about", DisplayOrder = 6 },
                    new SiteContent { SectionKey = "about.card2.title", ContentValue = "Automation & ETL Pipelines", ContentType = "text", DisplayLabel = "Card 2 — Title", GroupName = "about", DisplayOrder = 7 },
                    new SiteContent { SectionKey = "about.card2.desc", ContentValue = "Building automated Python & R scripts for KoboToolbox REST API data ingestion, automated data cleaning, spatial validation, and real-time database synchronization.", ContentType = "text", DisplayLabel = "Card 2 — Description", GroupName = "about", DisplayOrder = 8 },
                    new SiteContent { SectionKey = "about.card3.icon", ContentValue = "📈", ContentType = "emoji", DisplayLabel = "Card 3 — Icon Emoji", GroupName = "about", DisplayOrder = 9 },
                    new SiteContent { SectionKey = "about.card3.title", ContentValue = "Analytics & BI Dashboards", ContentType = "text", DisplayLabel = "Card 3 — Title", GroupName = "about", DisplayOrder = 10 },
                    new SiteContent { SectionKey = "about.card3.desc", ContentValue = "Developing executive Power BI dashboards with DAX measures, automated reporting schedules, and key performance metric tracking to turn raw data into strategic actions.", ContentType = "text", DisplayLabel = "Card 3 — Description", GroupName = "about", DisplayOrder = 11 },

                    // Skills Section
                    new SiteContent { SectionKey = "skills.section_subtitle", ContentValue = "Technical Toolkit", ContentType = "text", DisplayLabel = "Section Label", GroupName = "skills", DisplayOrder = 1 },
                    new SiteContent { SectionKey = "skills.section_title", ContentValue = "Tools, Technologies & Languages", ContentType = "text", DisplayLabel = "Section Heading", GroupName = "skills", DisplayOrder = 2 },
                    new SiteContent { SectionKey = "skills.1.icon", ContentValue = "🐍", ContentType = "emoji", DisplayLabel = "Skill 1 — Icon", GroupName = "skills", DisplayOrder = 3 },
                    new SiteContent { SectionKey = "skills.1.name", ContentValue = "Python", ContentType = "text", DisplayLabel = "Skill 1 — Name", GroupName = "skills", DisplayOrder = 4 },
                    new SiteContent { SectionKey = "skills.1.desc", ContentValue = "Pandas, NumPy, Scripting", ContentType = "text", DisplayLabel = "Skill 1 — Description", GroupName = "skills", DisplayOrder = 5 },
                    new SiteContent { SectionKey = "skills.2.icon", ContentValue = "📊", ContentType = "emoji", DisplayLabel = "Skill 2 — Icon", GroupName = "skills", DisplayOrder = 6 },
                    new SiteContent { SectionKey = "skills.2.name", ContentValue = "R Programming", ContentType = "text", DisplayLabel = "Skill 2 — Name", GroupName = "skills", DisplayOrder = 7 },
                    new SiteContent { SectionKey = "skills.2.desc", ContentValue = "ggplot2, Tidyverse, Stats", ContentType = "text", DisplayLabel = "Skill 2 — Description", GroupName = "skills", DisplayOrder = 8 },
                    new SiteContent { SectionKey = "skills.3.icon", ContentValue = "⚡", ContentType = "emoji", DisplayLabel = "Skill 3 — Icon", GroupName = "skills", DisplayOrder = 9 },
                    new SiteContent { SectionKey = "skills.3.name", ContentValue = "Power BI", ContentType = "text", DisplayLabel = "Skill 3 — Name", GroupName = "skills", DisplayOrder = 10 },
                    new SiteContent { SectionKey = "skills.3.desc", ContentValue = "DAX, Power Query, Data Models", ContentType = "text", DisplayLabel = "Skill 3 — Description", GroupName = "skills", DisplayOrder = 11 },
                    new SiteContent { SectionKey = "skills.4.icon", ContentValue = "📋", ContentType = "emoji", DisplayLabel = "Skill 4 — Icon", GroupName = "skills", DisplayOrder = 12 },
                    new SiteContent { SectionKey = "skills.4.name", ContentValue = "KoboToolbox", ContentType = "text", DisplayLabel = "Skill 4 — Name", GroupName = "skills", DisplayOrder = 13 },
                    new SiteContent { SectionKey = "skills.4.desc", ContentValue = "XLSForm, REST API, Field Work", ContentType = "text", DisplayLabel = "Skill 4 — Description", GroupName = "skills", DisplayOrder = 14 },
                    new SiteContent { SectionKey = "skills.5.icon", ContentValue = "🎯", ContentType = "emoji", DisplayLabel = "Skill 5 — Icon", GroupName = "skills", DisplayOrder = 15 },
                    new SiteContent { SectionKey = "skills.5.name", ContentValue = "Meta Ads & Graph API", ContentType = "text", DisplayLabel = "Skill 5 — Name", GroupName = "skills", DisplayOrder = 16 },
                    new SiteContent { SectionKey = "skills.5.desc", ContentValue = "Performance Marketing, GA4", ContentType = "text", DisplayLabel = "Skill 5 — Description", GroupName = "skills", DisplayOrder = 17 },
                    new SiteContent { SectionKey = "skills.6.icon", ContentValue = "🗄️", ContentType = "emoji", DisplayLabel = "Skill 6 — Icon", GroupName = "skills", DisplayOrder = 18 },
                    new SiteContent { SectionKey = "skills.6.name", ContentValue = "SQL & Databases", ContentType = "text", DisplayLabel = "Skill 6 — Name", GroupName = "skills", DisplayOrder = 19 },
                    new SiteContent { SectionKey = "skills.6.desc", ContentValue = "PostgreSQL, SQLite, SQL Server", ContentType = "text", DisplayLabel = "Skill 6 — Description", GroupName = "skills", DisplayOrder = 20 },
                    new SiteContent { SectionKey = "skills.7.icon", ContentValue = "☁️", ContentType = "emoji", DisplayLabel = "Skill 7 — Icon", GroupName = "skills", DisplayOrder = 21 },
                    new SiteContent { SectionKey = "skills.7.name", ContentValue = "Cloud & Azure", ContentType = "text", DisplayLabel = "Skill 7 — Name", GroupName = "skills", DisplayOrder = 22 },
                    new SiteContent { SectionKey = "skills.7.desc", ContentValue = "Azure Data Factory, App Service", ContentType = "text", DisplayLabel = "Skill 7 — Description", GroupName = "skills", DisplayOrder = 23 },
                    new SiteContent { SectionKey = "skills.8.icon", ContentValue = "💻", ContentType = "emoji", DisplayLabel = "Skill 8 — Icon", GroupName = "skills", DisplayOrder = 24 },
                    new SiteContent { SectionKey = "skills.8.name", ContentValue = "ASP.NET Core", ContentType = "text", DisplayLabel = "Skill 8 — Name", GroupName = "skills", DisplayOrder = 25 },
                    new SiteContent { SectionKey = "skills.8.desc", ContentValue = "C#, Web APIs, Custom Systems", ContentType = "text", DisplayLabel = "Skill 8 — Description", GroupName = "skills", DisplayOrder = 26 },

                    // Contact Section
                    new SiteContent { SectionKey = "contact.section_subtitle", ContentValue = "Get In Touch", ContentType = "text", DisplayLabel = "Section Label", GroupName = "contact", DisplayOrder = 1 },
                    new SiteContent { SectionKey = "contact.section_title", ContentValue = "Let's Discuss Your Data & Automation Needs", ContentType = "text", DisplayLabel = "Section Heading", GroupName = "contact", DisplayOrder = 2 },
                    new SiteContent { SectionKey = "contact.email", ContentValue = "contact@portfolio.domain", ContentType = "text", DisplayLabel = "Email Address", GroupName = "contact", DisplayOrder = 3 },
                    new SiteContent { SectionKey = "contact.location", ContentValue = "Remote & On-Site Global Consulting", ContentType = "text", DisplayLabel = "Location / Availability", GroupName = "contact", DisplayOrder = 4 },
                    new SiteContent { SectionKey = "contact.services", ContentValue = "Data Systems, Automation Pipelines, BI Dashboards", ContentType = "text", DisplayLabel = "Services Summary", GroupName = "contact", DisplayOrder = 5 },
                    new SiteContent { SectionKey = "contact.linkedin", ContentValue = "https://linkedin.com", ContentType = "url", DisplayLabel = "LinkedIn Profile URL", GroupName = "contact", DisplayOrder = 6 },
                    new SiteContent { SectionKey = "contact.github", ContentValue = "https://github.com", ContentType = "url", DisplayLabel = "GitHub Profile URL", GroupName = "contact", DisplayOrder = 7 },
                    new SiteContent { SectionKey = "contact.twitter", ContentValue = "https://twitter.com", ContentType = "url", DisplayLabel = "X / Twitter Profile URL", GroupName = "contact", DisplayOrder = 8 },

                    // Footer
                    new SiteContent { SectionKey = "footer.name", ContentValue = "Information Management Specialist & Data Analyst", ContentType = "text", DisplayLabel = "Footer Name / Title", GroupName = "footer", DisplayOrder = 1 },
                };

                context.SiteContents.AddRange(contents);
                context.SaveChanges();
            }
        }
    }
}
