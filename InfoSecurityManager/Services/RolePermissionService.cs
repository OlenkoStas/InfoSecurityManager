using InfoSecurityManager.Constants;
using InfoSecurityManager.Constants.Enums;
using InfoSecurityManager.Data;
using InfoSecurityManager.Permissions.Definitions;
using InfoSecurityManager.Permissions.Modules.Incidents;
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
                .Where(c => c.Type == ClaimConstants.Permission)
                .Select(c => c.Value)
                .ToList();

            var categories = permissions.GroupBy(p => new
            {
                p.CategoryId,
                p.Category.Name,
                p.Category.SortOrder
            })
                .OrderBy(group => group.Key.SortOrder)
                .Select(group => new PermissionCategoryGroupViewModel
                {
                    CategoryId = group.Key.CategoryId,
                    CategoryName = group.Key.Name,

                    Permissions = group.OrderBy(p => p.Name)
                    .Select(p => new RolePermissionItemViewModel
                    {
                        Code = p.Code,
                        Name = p.Name,
                        Description = p.Description,
                        IsSelected = selectedCodes.Contains(p.Code)
                    }).ToList()
                }).ToList();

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
            selectedPermissionCodes ??= new List<string>();

            var role = await _roleManager.FindByIdAsync(roleId);

            if (role == null)
            {
                return (false, "Роль не знайдено.");
            }

            var systemRoles = Enum.GetNames(typeof(SystemRoles));
            if (systemRoles.Contains(role.Name, StringComparer.OrdinalIgnoreCase))
            {
                return (false, "Не можна змінювати дозволи системної ролі.");
            }

            var validCodes = await _context.Permissions
                .AsNoTracking()
                .Where(p => selectedPermissionCodes.Contains(p.Code))
                .Select(p => p.Code)
                .Distinct()
                .ToListAsync();

            if (validCodes.Count != selectedPermissionCodes.Distinct().Count())
            {
                return (false, "Передано невідомий або недійсний код дозволу.");
            }

            if (string.Equals(role.Name, SystemRoles.User.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                var requiredPermission = IncidentPermissionCode.INCIDENTS_VIEW.ToString();

                if (!selectedPermissionCodes.Contains(requiredPermission))
                {
                    return (false, $"Роль {SystemRoles.User.ToString()} повинна обов'язково мати дозвіл на перегляд інцидентів.");
                }
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            var existingClaims = await _roleManager.GetClaimsAsync(role);

            var permissionClaims = existingClaims.Where(c => c.Type == ClaimConstants.Permission).ToList();

            foreach (var claim in permissionClaims)
            {
                var result = await _roleManager.RemoveClaimAsync(role, claim);

                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();

                    return (false, "Не вдалося видалити попередні дозволи ролі.");
                }
            }

            foreach (var code in validCodes)
            {
                var result = await _roleManager.AddClaimAsync(role, new Claim(ClaimConstants.Permission, code));

                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();

                    return (false, "Не вдалося призначити дозвіл ролі.");
                }
            }

            await transaction.CommitAsync();

            return (true, string.Empty);
        }

    }
}