using InfoSecurityManager.Models;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace InfoSecurityManager.Services
{
    public class AuditHashService
    {
        private readonly byte[] _key;

        public AuditHashService(IConfiguration configuration)
        {
            var key = configuration["Audit:HmacKey"];

            if (string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidOperationException("Не налаштовано секретний ключ Audit:HmacKey.");
            }

            _key = Convert.FromBase64String(key);
        }
        public string CalculateHash(AuditLog log)
        {
            var data = new
            {
                log.Action,
                log.Details,
                log.UserName,
                Timestamp = log.Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fffffff", CultureInfo.InvariantCulture),
                log.IpAddress,
                log.PreviousHash
            };

            var json = JsonSerializer.Serialize(data);
            var bytes = Encoding.UTF8.GetBytes(json);
            var hashBytes = HMACSHA256.HashData(_key, bytes);

            return Convert.ToHexString(hashBytes);
        }
    }
}
