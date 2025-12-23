using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkLogs.Core.Entities;

namespace WorkLogs.Data.Seeders
{
    /// <summary>
    /// Database seeder for initial data
    /// </summary>
    public class DatabaseSeeder
    {
        private readonly WorkLogsDbContext _context;
        
        public DatabaseSeeder(WorkLogsDbContext context)
        {
            _context = context;
        }
        
        public async Task SeedAsync()
        {
            // Ensure database is created
            await _context.Database.EnsureCreatedAsync();
            
            // Seed system templates
            await SeedSystemTemplatesAsync();
            
            // Seed default user (for single-user setup)
            await SeedDefaultUserAsync();
        }
        
        private async Task SeedSystemTemplatesAsync()
        {
            if (await _context.WorkLogTemplates.AnyAsync(t => t.IsSystem))
                return; // Already seeded
            
            var templates = new List<WorkLogTemplate>
            {
                new WorkLogTemplate
                {
                    Name = "Standard",
                    Description = "Standard work log template with common sections",
                    IsSystem = true,
                    IsDefault = true,
                    Sections = new List<TemplatSection>
                    {
                        new TemplatSection { SectionName = "✅ Completed", DisplayOrder = 1, Icon = "✅" },
                        new TemplatSection { SectionName = "🔃 In Progress", DisplayOrder = 2, Icon = "🔃" },
                        new TemplatSection { SectionName = "🧠 Learnings / Notes", DisplayOrder = 3, Icon = "🧠" },
                        new TemplatSection { SectionName = "🚧 Blockers", DisplayOrder = 4, Icon = "🚧" }
                    }
                },
                new WorkLogTemplate
                {
                    Name = "Developer",
                    Description = "Template optimized for software developers",
                    IsSystem = true,
                    Sections = new List<TemplatSection>
                    {
                        new TemplatSection { SectionName = "✅ Completed Tasks", DisplayOrder = 1, Icon = "✅" },
                        new TemplatSection { SectionName = "🔧 Code Reviews", DisplayOrder = 2, Icon = "🔧" },
                        new TemplatSection { SectionName = "🐛 Bugs Fixed", DisplayOrder = 3, Icon = "🐛" },
                        new TemplatSection { SectionName = "🔃 In Progress", DisplayOrder = 4, Icon = "🔃" },
                        new TemplatSection { SectionName = "📚 Learning & Research", DisplayOrder = 5, Icon = "📚" },
                        new TemplatSection { SectionName = "🚧 Blockers / Issues", DisplayOrder = 6, Icon = "🚧" }
                    }
                },
                new WorkLogTemplate
                {
                    Name = "Manager",
                    Description = "Template for managers and team leads",
                    IsSystem = true,
                    Sections = new List<TemplatSection>
                    {
                        new TemplatSection { SectionName = "✅ Completed", DisplayOrder = 1, Icon = "✅" },
                        new TemplatSection { SectionName = "👥 Team Meetings", DisplayOrder = 2, Icon = "👥" },
                        new TemplatSection { SectionName = "📊 Reviews & Approvals", DisplayOrder = 3, Icon = "📊" },
                        new TemplatSection { SectionName = "🎯 Planning & Strategy", DisplayOrder = 4, Icon = "🎯" },
                        new TemplatSection { SectionName = "⚠️ Issues & Concerns", DisplayOrder = 5, Icon = "⚠️" }
                    }
                },
                new WorkLogTemplate
                {
                    Name = "Minimal",
                    Description = "Minimal template with just two sections",
                    IsSystem = true,
                    Sections = new List<TemplatSection>
                    {
                        new TemplatSection { SectionName = "✅ Done", DisplayOrder = 1, Icon = "✅" },
                        new TemplatSection { SectionName = "📋 Todo", DisplayOrder = 2, Icon = "📋" }
                    }
                }
            };
            
            await _context.WorkLogTemplates.AddRangeAsync(templates);
            await _context.SaveChangesAsync();
        }
        
        private async Task SeedDefaultUserAsync()
        {
            if (await _context.Users.AnyAsync())
                return; // Users already exist
            
            // Create default user based on config.json
            var defaultUser = new User
            {
                Username = "saptarshi.banerjee",
                Email = "saptarshi.banerjee@ibps.in",
                Name = "Saptarshi Banerjee",
                Title = "Deputy Manager",
                Department = "IT",
                IntercomNumber = "7208",
                PasswordHash = null, // Will be set when authentication is implemented
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            
            await _context.Users.AddAsync(defaultUser);
            await _context.SaveChangesAsync();
            
            // Create default email configuration
            var emailConfig = new EmailConfiguration
            {
                UserId = defaultUser.Id,
                ConfigurationType = "SMTP",
                DefaultRecipient = "saptarshi.banerjee@ibps.in",
                DefaultBcc = "saptarshi.banerjee@ibps.in",
                SubjectPrefix = "Work Log -",
                UseOutlookCom = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            
            await _context.EmailConfigurations.AddAsync(emailConfig);
            await _context.SaveChangesAsync();
        }
    }
}
