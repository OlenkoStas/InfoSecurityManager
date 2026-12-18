
using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace InfoSecurityManager.Services
{
    public class AuditService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditService(ApplicationDbContext context, IHttpContextAccessor accessor)
        {
            _dbContext = context;
            _httpContextAccessor = accessor;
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
            auditLog.Hash = CalculateHash(auditLog);

            _dbContext.AuditLogs.Add(auditLog);

            await _dbContext.SaveChangesAsync();

            await transaction.CommitAsync();
        }

        private static string CalculateHash(AuditLog log)
        {
            var data = new
            {
                log.Action,
                log.Details,
                log.UserName,
                log.Timestamp,
                log.IpAddress,
                log.PreviousHash
            };

            var json = JsonSerializer.Serialize(data);

            var bytes = Encoding.UTF8.GetBytes(json);

            var hashBytes = SHA256.HashData(bytes);

            return Convert.ToHexString(hashBytes);
        }
    }
}
