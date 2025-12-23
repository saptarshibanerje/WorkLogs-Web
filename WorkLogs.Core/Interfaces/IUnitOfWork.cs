using System;
using System.Threading.Tasks;
using WorkLogs.Core.Entities;

namespace WorkLogs.Core.Interfaces
{
    /// <summary>
    /// Unit of Work pattern for managing database transactions
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        // Repositories
        IRepository<User> Users { get; }
        IRepository<WorkLogEntry> WorkLogEntries { get; }
        IRepository<WorkLogSection> WorkLogSections { get; }
        IRepository<WorkLogItem> WorkLogItems { get; }
        IRepository<WorkLogTemplate> WorkLogTemplates { get; }
        IRepository<TemplatSection> TemplateSections { get; }
        IRepository<UserSettings> UserSettings { get; }
        IRepository<EmailConfiguration> EmailConfigurations { get; }
        IRepository<SearchHistory> SearchHistory { get; }
        IRepository<AuditLog> AuditLogs { get; }
        
        // Transaction management
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
