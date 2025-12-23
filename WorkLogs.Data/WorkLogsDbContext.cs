using Microsoft.EntityFrameworkCore;
using WorkLogs.Core.Entities;

namespace WorkLogs.Data
{
    /// <summary>
    /// Database context for WorkLogs application
    /// Configured to work with PostgreSQL but can be switched to other databases
    /// </summary>
    public class WorkLogsDbContext : DbContext
    {
        public WorkLogsDbContext(DbContextOptions<WorkLogsDbContext> options) : base(options)
        {
        }
        
        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<WorkLogEntry> WorkLogEntries { get; set; }
        public DbSet<WorkLogSection> WorkLogSections { get; set; }
        public DbSet<WorkLogItem> WorkLogItems { get; set; }
        public DbSet<WorkLogTemplate> WorkLogTemplates { get; set; }
        public DbSet<TemplatSection> TemplateSections { get; set; }
        public DbSet<UserSettings> UserSettings { get; set; }
        public DbSet<EmailConfiguration> EmailConfigurations { get; set; }
        public DbSet<SearchHistory> SearchHistories { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // User configurations
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Title).HasMaxLength(100);
                entity.Property(e => e.Department).HasMaxLength(100);
                entity.Property(e => e.MobileNumber).HasMaxLength(20);
                entity.Property(e => e.IntercomNumber).HasMaxLength(20);
                
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                
                // Self-referencing relationship for Manager
                entity.HasOne(e => e.Manager)
                      .WithMany(e => e.Subordinates)
                      .HasForeignKey(e => e.ManagerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            
            // WorkLogEntry configurations
            modelBuilder.Entity<WorkLogEntry>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.LogDate).IsRequired();
                entity.Property(e => e.Title).HasMaxLength(500);
                entity.Property(e => e.SentTo).HasMaxLength(1000);
                
                entity.HasIndex(e => new { e.UserId, e.LogDate }).IsUnique();
                
                entity.HasOne(e => e.User)
                      .WithMany(u => u.WorkLogEntries)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                // Self-referencing for linking entries
                entity.HasOne(e => e.LinkedFromEntry)
                      .WithMany(e => e.LinkedToEntries)
                      .HasForeignKey(e => e.LinkedFromEntryId)
                      .OnDelete(DeleteBehavior.SetNull);
            });
            
            // WorkLogSection configurations
            modelBuilder.Entity<WorkLogSection>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SectionName).IsRequired().HasMaxLength(200);
                
                entity.HasOne(e => e.WorkLogEntry)
                      .WithMany(w => w.Sections)
                      .HasForeignKey(e => e.WorkLogEntryId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            
            // WorkLogItem configurations
            modelBuilder.Entity<WorkLogItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Content).IsRequired();
                entity.Property(e => e.ProjectTag).HasMaxLength(100);
                entity.Property(e => e.Priority).HasMaxLength(20);
                entity.Property(e => e.HoursSpent).HasColumnType("decimal(5,2)");
                
                entity.HasOne(e => e.WorkLogSection)
                      .WithMany(s => s.Items)
                      .HasForeignKey(e => e.WorkLogSectionId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                // Self-referencing for linking items
                entity.HasOne(e => e.LinkedFromItem)
                      .WithMany(e => e.LinkedToItems)
                      .HasForeignKey(e => e.LinkedFromItemId)
                      .OnDelete(DeleteBehavior.SetNull);
            });
            
            // WorkLogTemplate configurations
            modelBuilder.Entity<WorkLogTemplate>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                
                entity.HasOne(e => e.User)
                      .WithMany(u => u.Templates)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            
            // TemplateSection configurations
            modelBuilder.Entity<TemplatSection>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SectionName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Icon).HasMaxLength(50);
                
                entity.HasOne(e => e.Template)
                      .WithMany(t => t.Sections)
                      .HasForeignKey(e => e.TemplateId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            
            // UserSettings configurations
            modelBuilder.Entity<UserSettings>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SettingKey).IsRequired().HasMaxLength(100);
                entity.Property(e => e.SettingValue).IsRequired();
                entity.Property(e => e.SettingType).IsRequired().HasMaxLength(50);
                
                entity.HasIndex(e => new { e.UserId, e.SettingKey }).IsUnique();
                
                entity.HasOne(e => e.User)
                      .WithMany(u => u.UserSettings)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            
            // EmailConfiguration configurations
            modelBuilder.Entity<EmailConfiguration>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ConfigurationType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.SmtpServer).HasMaxLength(255);
                entity.Property(e => e.SmtpUsername).HasMaxLength(255);
                entity.Property(e => e.DefaultRecipient).HasMaxLength(500);
                entity.Property(e => e.SubjectPrefix).HasMaxLength(100);
                
                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            
            // SearchHistory configurations
            modelBuilder.Entity<SearchHistory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SearchQuery).IsRequired().HasMaxLength(500);
                entity.Property(e => e.SearchName).HasMaxLength(200);
                
                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            
            // AuditLog configurations
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.EntityName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Action).IsRequired().HasMaxLength(50);
                entity.Property(e => e.IpAddress).HasMaxLength(50);
                
                entity.HasIndex(e => new { e.EntityName, e.EntityId });
                entity.HasIndex(e => e.CreatedAt);
                
                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
