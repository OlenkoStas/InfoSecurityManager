using InfoSecurityManager.Constants;
using InfoSecurityManager.Data;
using InfoSecurityManager.Permissions.Definitions;
using InfoSecurityManager.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace InfoSecurityManager.Services
{
    public class RolePermissionService
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;

        public RolePermissionService(ApplicationDbContext context, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _roleManager = roleManager;
        }

        // Отримання дозволів конкретної ролі
        public async Task<RolePermissionsViewModel?> GetRolePermissionsAsync(string roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);

            if (role == null)
            {
                return null;
            }

            var permissions = await _context.Permissions
                .AsNoTracking()
                .Include(p => p.Category)
                .OrderBy(p => p.Category.SortOrder)
                .ThenBy(p => p.Name)
                .ToListAsync();

            var roleClaims = await _roleManager.GetClaimsAsync(role);

            var selectedCodes = roleClaims
                .Where(c => c.Type == PermissionPolicy.Claim)
                .Select(c => c.Value)
                .ToList();

            var categories = permissions
                .GroupBy(p => p.Category)
                .Select(group => new PermissionCategoryGroupViewModel
                {
                    CategoryId = group.Key.Id,
                    CategoryName = group.Key.Name,

                    Permissions = group.Select(p =>
                        new RolePermissionItemViewModel
                        {
                            Code = p.Code,
                            Name = p.Name,
                            Description = p.Description,
                            IsSelected = selectedCodes.Contains(p.Code)
                        }).ToList()
                })
                .ToList();

            return new RolePermissionsViewModel
            {
                RoleId = role.Id,
                RoleName = role.Name ?? string.Empty,
                Categories = categories,
                SelectedPermissionCodes = selectedCodes
            };
        }

        // Збереження дозволів ролі
        public async Task<(bool Success, string Error)> UpdateRolePermissionsAsync(string roleId, List<string> selectedPermissionCodes)
        {
            var role = await _roleManager.FindByIdAsync(roleId);

            if (role == null)
            {
                return (false, "Роль не знайдено.");
            }

            if (role.Name == nameof(SystemRoles.Administrator))
            {
                return (false, "Адміністратору не потрібно призначати дозволи вручну.");
            }

            var validCodes = await _context.Permissions
                .AsNoTracking()
                .Where(p => selectedPermissionCodes.Contains(p.Code))
                .Select(p => p.Code)
                .Distinct()
                .ToListAsync();

            var existingClaims = await _roleManager.GetClaimsAsync(role);

            var permissionClaims = existingClaims.Where(c => c.Type == PermissionPolicy.Claim).ToList();

            foreach (var claim in permissionClaims)
            {
                var result = await _roleManager.RemoveClaimAsync(role, claim);

                if (!result.Succeeded)
                {
                    return (false, "Не вдалося видалити попередні дозволи ролі.");
                }
            }

            foreach (var code in validCodes)
            {
                var result = await _roleManager.AddClaimAsync(role, new Claim(PermissionPolicy.Claim, code));

                if (!result.Succeeded)
                {
                    return (false, "Не вдалося призначити дозвіл ролі.");
                }
            }

            return (true, string.Empty);
        }

    }
}