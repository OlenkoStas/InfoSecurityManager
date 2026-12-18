using InfoSecurityManager.Models;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace InfoSecurityManager.Services
{
    public class AuditHashService
    {
        public string CalculateHash(AuditLog log)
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
