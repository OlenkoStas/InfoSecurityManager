
using InfoSecurityManager.Data;
using Microsoft.EntityFrameworkCore;

namespace InfoSecurityManager.Services
{
    public class AuditIntegrityService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly AuditHashService _auditHashService;

        public AuditIntegrityService(ApplicationDbContext dbContext, AuditHashService auditHashService)
        {
            _dbContext = dbContext;
            _auditHashService = auditHashService;
        }

        public async Task<AuditIntegrityResult> VerifyAsync()
        {
            var logs = await _dbContext.AuditLogs.AsNoTracking().OrderBy(x => x.Id).ToListAsync();

            var result = new AuditIntegrityResult
            {
                TotalRecords = logs.Count
            };

            if (result.TotalRecords == 0)
            {
                return result;
            }

            string? expectedPreviousHash = null;

            foreach (var log in logs)
            {
                if (string.IsNullOrWhiteSpace(log.Hash))
                {
                    result.IsValid = false;
                    result.Errors.Add($"Відсутній хеш запису ID {log.Id}.");
                    continue;
                }

                // Перевіряємо зв'язок із попереднім записом.
                if (!string.Equals(log.PreviousHash, expectedPreviousHash, StringComparison.Ordinal))
                {
                    result.IsValid = false;
                    result.Errors.Add($"Порушено послідовність запису ID {log.Id}.");
                }

                // Перераховуємо хеш поточного запису.
                var calculatedHash = _auditHashService.CalculateHash(log);

                if (!string.Equals(log.Hash, calculatedHash, StringComparison.Ordinal))
                {
                    result.IsValid = false;
                    result.Errors.Add($"Виявлено зміну даних запису ID {log.Id}.");
                }

                expectedPreviousHash = log.Hash;
                result.VerifiedRecords++;
            }

            result.IsValid = result.Errors.Count == 0;

            return result;
        }
    }

    public class AuditIntegrityResult
    {
        public bool IsValid { get; set; } = true;

        public int TotalRecords { get; set; }

        public int VerifiedRecords { get; set; }

        public List<string> Errors { get; set; } = new();
    }
}
