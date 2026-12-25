
using InfoSecurityManager.Constants;
using InfoSecurityManager.Constants.Enums;
using InfoSecurityManager.Permissions.Modules.Incidents;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace InfoSecurityManager.Permissions.Initialization
{
    public class SystemRolePermissionInitializer
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public SystemRolePermissionInitializer(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task InitializeAsync()
        {
            var userRole = await _roleManager.FindByNameAsync(SystemRoles.User.ToString());

            if (userRole == null)
            {
                throw new InvalidOperationException($"Системну роль {SystemRoles.User} не знайдено.");
            }

            var requiredPermission = IncidentPermissionCode.INCIDENTS_VIEW.ToString();

            var claims = await _roleManager.GetClaimsAsync(userRole);

            var hasPermission = claims.Any(c =>
                c.Type == ClaimConstants.Permission &&
                c.Value == requiredPermission);

            if (!hasPermission)
            {
                var result = await _roleManager.AddClaimAsync(userRole, new Claim(ClaimConstants.Permission, requiredPermission));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException("Не вдалося призначити мінімальний дозвіл ролі User.");
                }
            }
        }
    }
}
