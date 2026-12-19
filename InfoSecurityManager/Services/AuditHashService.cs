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

            try
            {
                _key = Convert.FromBase64String(key);
            }
            catch (FormatException)
            {
                throw new InvalidOperationException("Секретний ключ HMAC має некоректний формат Base64.");
            }

            if (_key.Length != 32)
            {
                throw new InvalidOperationException("Ключ HMAC повинен мати довжину 256 біт (32 байти).");
            }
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
