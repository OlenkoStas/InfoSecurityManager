using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
using InfoSecurityManager.Permissions.Definitions;
using Microsoft.EntityFrameworkCore;

namespace InfoSecurityManager.Services
{
    public class PermissionDefinitionSyncService
    {
        private readonly ApplicationDbContext _context;
        private readonly PermissionDefinitionRegistry _registry;

        public PermissionDefinitionSyncService(ApplicationDbContext context, PermissionDefinitionRegistry registry)
        {
            _context = context;
            _registry = registry;
        }

        public async Task SyncAsync()
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await SyncCategoriesAsync();
                await SyncPermissionsAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task SyncCategoriesAsync()
        {
            var definitions = _registry.GetCategories();

            var existingCategories = await _context.PermissionCategories.ToDictionaryAsync(category => category.Code, StringComparer.OrdinalIgnoreCase);

            foreach (var definition in definitions)
            {
                if (existingCategories.TryGetValue(definition.Code, out var existingCategory))
                {
                    existingCategory.Name = definition.Name;
                    existingCategory.Description = definition.Description;
                    existingCategory.SortOrder = definition.SortOrder;

                    continue;
                }

                var category = new PermissionCategory
                {
                    Code = definition.Code,
                    Name = definition.Name,
                    Description = definition.Description,
                    SortOrder = definition.SortOrder
                };

                _context.PermissionCategories.Add(category);

                existingCategories.Add(definition.Code, category);
            }

            await _context.SaveChangesAsync();
        }

        private async Task SyncPermissionsAsync()
        {
            var definitions = _registry.GetPermissions();

            var existingPermissions = await _context.Permissions.ToDictionaryAsync(permission => permission.Code, StringComparer.OrdinalIgnoreCase);

            var existingCategories = await _context.PermissionCategories.ToDictionaryAsync(category => category.Code, StringComparer.OrdinalIgnoreCase);

            foreach (var definition in definitions)
            {
                if (!existingCategories.TryGetValue(definition.CategoryCode, out var category))
                {
                    throw new InvalidOperationException($"Категорію дозволу '{definition.CategoryCode}' не знайдено.");
                }

                if (existingPermissions.TryGetValue(definition.Code, out var existingPermission))
                {
                    existingPermission.Name = definition.Name;
                    existingPermission.Description = definition.Description;
                    existingPermission.CategoryId = category.Id;

                    continue;
                }

                var permission = new Permission
                {
                    Code = definition.Code,
                    Name = definition.Name,
                    Description = definition.Description,
                    CategoryId = category.Id
                };

                _context.Permissions.Add(permission);

                existingPermissions.Add(definition.Code, permission);
            }

            await _context.SaveChangesAsync();
        }
    }
}