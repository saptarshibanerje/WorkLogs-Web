using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Threading.Tasks;
using WorkLogs.Core.Entities;
using WorkLogs.Core.Interfaces;

namespace WorkLogs.Data.Repositories
{
    /// <summary>
    /// Unit of Work implementation for managing database transactions
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly WorkLogsDbContext _context;
        private IDbContextTransaction _transaction;
        
        // Repositories (lazy-loaded)
        private IRepository<User> _users;
        private IRepository<WorkLogEntry> _workLogEntries;
        private IRepository<WorkLogSection> _workLogSections;
        private IRepository<WorkLogItem> _workLogItems;
        private IRepository<WorkLogTemplate> _workLogTemplates;
        private IRepository<TemplatSection> _templateSections;
        private IRepository<UserSettings> _userSettings;
        private IRepository<EmailConfiguration> _emailConfigurations;
        private IRepository<SearchHistory> _searchHistory;
        private IRepository<AuditLog> _auditLogs;
        
        public UnitOfWork(WorkLogsDbContext context)
        {
            _context = context;
        }
        
        // Repository properties with lazy initialization
        public IRepository<User> Users => _users ??= new Repository<User>(_context);
        public IRepository<WorkLogEntry> WorkLogEntries => _workLogEntries ??= new Repository<WorkLogEntry>(_context);
        public IRepository<WorkLogSection> WorkLogSections => _workLogSections ??= new Repository<WorkLogSection>(_context);
        public IRepository<WorkLogItem> WorkLogItems => _workLogItems ??= new Repository<WorkLogItem>(_context);
        public IRepository<WorkLogTemplate> WorkLogTemplates => _workLogTemplates ??= new Repository<WorkLogTemplate>(_context);
        public IRepository<TemplatSection> TemplateSections => _templateSections ??= new Repository<TemplatSection>(_context);
        public IRepository<UserSettings> UserSettings => _userSettings ??= new Repository<UserSettings>(_context);
        public IRepository<EmailConfiguration> EmailConfigurations => _emailConfigurations ??= new Repository<EmailConfiguration>(_context);
        public IRepository<SearchHistory> SearchHistory => _searchHistory ??= new Repository<SearchHistory>(_context);
        public IRepository<AuditLog> AuditLogs => _auditLogs ??= new Repository<AuditLog>(_context);
        
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
        
        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }
        
        public async Task CommitTransactionAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                await _transaction.CommitAsync();
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }
        
        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
        
        public void Dispose()
        {
            _transaction?.Dispose();
            _context?.Dispose();
        }
    }
}
