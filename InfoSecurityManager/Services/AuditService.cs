
using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace InfoSecurityManager.Services
{
    public class AuditService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AuditHashService _auditHashService;

        public AuditService(ApplicationDbContext context, IHttpContextAccessor accessor, AuditHashService auditHashService)
        {
            _dbContext = context;
            _httpContextAccessor = accessor;
            _auditHashService = auditHashService;
        }

        public async Task LogAsync(string action, string details, string? userName = null)
        {
            // Захищаємо послідовність додавання записів
            //await using var transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var httpContext = _httpContextAccessor.HttpContext;

            var auditLog = new AuditLog
            {
                Action = action,
                Details = details,
                UserName = userName ?? httpContext?.User?.Identity?.Name ?? "Анонімний користувач",
                Timestamp = DateTime.UtcNow,
                IpAddress = httpContext?.Connection?.RemoteIpAddress?.ToString()
            };

            IDbContextTransaction? transaction = null;

            try
            {
                if (_dbContext.Database.CurrentTransaction == null)
                {
                    transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                }

                var lastLog = await _dbContext.AuditLogs.OrderByDescending(x => x.Id).FirstOrDefaultAsync();
                auditLog.PreviousHash = lastLog?.Hash;
                auditLog.Hash = _auditHashService.CalculateHash(auditLog);

                _dbContext.AuditLogs.Add(auditLog);

                await _dbContext.SaveChangesAsync();

                // Завершуємо тільки власну транзакцію.
                if (transaction != null)
                {
                    await transaction.CommitAsync();
                }
            }
            catch (Exception)
            {
                if (transaction != null)
                {
                    await transaction.RollbackAsync();
                }

                throw;
            }
            finally
            {
                if (transaction != null)
                {
                    await transaction.DisposeAsync();
                }
            }
        }
    }
}
