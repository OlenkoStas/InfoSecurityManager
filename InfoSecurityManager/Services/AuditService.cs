using InfoSecurityManager.Data;
using InfoSecurityManager.Models;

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
            var httpContext = _httpContextAccessor.HttpContext;

            var auditLog = new AuditLog
            {
                Action = action,
                Details = details,
                UserName = userName ?? httpContext?.User?.Identity?.Name ?? "Анонімний користувач",
                Timestamp = DateTime.UtcNow,
                IpAddress = httpContext?.Connection?.RemoteIpAddress?.ToString()
            };

            _dbContext.AuditLogs.Add(auditLog);

            await _dbContext.SaveChangesAsync();
        }
    }
}
