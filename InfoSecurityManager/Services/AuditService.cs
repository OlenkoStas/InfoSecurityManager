
using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
using Microsoft.EntityFrameworkCore;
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
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var httpContext = _httpContextAccessor.HttpContext;

            // Отримуємо останній запис журналу
            var lastLog = await _dbContext.AuditLogs.OrderByDescending(x => x.Id).FirstOrDefaultAsync();

            var auditLog = new AuditLog
            {
                Action = action,
                Details = details,
                UserName = userName ?? httpContext?.User?.Identity?.Name ?? "Анонімний користувач",
                Timestamp = DateTime.UtcNow,
                IpAddress = httpContext?.Connection?.RemoteIpAddress?.ToString(),
                PreviousHash = lastLog?.Hash
            };

            // Формуємо контрольний хеш
            auditLog.Hash = _auditHashService.CalculateHash(auditLog);

            _dbContext.AuditLogs.Add(auditLog);

            await _dbContext.SaveChangesAsync();

            await transaction.CommitAsync();
        }
    }
}
