using InfoSecurityManager.Constants;
using InfoSecurityManager.Data;
using InfoSecurityManager.Permissions.Definitions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace InfoSecurityManager.Permissions.Authorization
{
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public PermissionAuthorizationHandler(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            var user = await _userManager.GetUserAsync(context.User);

            if (user == null)
            {
                return;
            }

            // Адміністратор має всі дозволи автоматично
            var userRoles = await _userManager.GetRolesAsync(user);

            if (userRoles.Contains(SystemRoles.Administrator.ToString(), StringComparer.OrdinalIgnoreCase))
            {
                context.Succeed(requirement);
                return;
            }

            // Перевіряємо дозволи всіх ролей користувача
            foreach (var roleName in userRoles)
            {
                var role = await _roleManager.FindByNameAsync(roleName);

                if (role == null)
                {
                    continue;
                }

                var claims = await _roleManager.GetClaimsAsync(role);

                var hasPermission = claims.Any(claim =>
                    claim.Type == ClaimConstants.Permission &&
                    claim.Value == requirement.PermissionCode);

                if (hasPermission)
                {
                    context.Succeed(requirement);
                    return;
                }
            }
        }
    }
}