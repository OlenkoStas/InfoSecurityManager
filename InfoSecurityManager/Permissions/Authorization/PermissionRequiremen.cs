using Microsoft.AspNetCore.Authorization;

namespace InfoSecurityManager.Permissions.Authorization
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string PermissionCode { get; }

        public PermissionRequirement(string permissionCode)
        {
            if (string.IsNullOrWhiteSpace(permissionCode))
            {
                throw new ArgumentException("Код дозволу не може бути порожнім.", nameof(permissionCode));
            }

            PermissionCode = permissionCode.Trim();
        }
    }
}