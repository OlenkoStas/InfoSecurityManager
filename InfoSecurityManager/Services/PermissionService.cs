using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
using Microsoft.EntityFrameworkCore;

namespace InfoSecurityManager.Services
{
    public class PermissionService
    {
        private readonly ApplicationDbContext _context;

        public PermissionService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Отримання всіх дозволів
        public async Task<List<Permission>> GetAllAsync()
        {
            return await _context.Permissions
                .AsNoTracking()
                .Include(p => p.Category)
                .OrderBy(p => p.Category.SortOrder)
                .ThenBy(p => p.Name)
                .ToListAsync();
        }

        // Отримання дозволу за ID
        public async Task<Permission?> GetByIdAsync(int id)
        {
            return await _context.Permissions
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Створення дозволу
        public async Task<(bool Success, string Error)> CreateAsync(Permission permission)
        {
            bool codeExists = await _context.Permissions.AnyAsync(p => p.Code == permission.Code);

            if (codeExists)
            {
                return (false, "Дозвіл із таким кодом вже існує.");
            }

            bool categoryExists = await _context.PermissionCategories.AnyAsync(c => c.Id == permission.CategoryId);

            if (!categoryExists)
            {
                return (false, "Обрану категорію не знайдено.");
            }

            _context.Permissions.Add(permission);

            await _context.SaveChangesAsync();

            return (true, string.Empty);
        }

        // Редагування дозволу
        public async Task<(bool Success, string Error)> UpdateAsync(Permission permission)
        {
            var existing = await _context.Permissions.FindAsync(permission.Id);

            if (existing == null)
            {
                return (false, "Дозвіл не знайдено.");
            }

            bool categoryExists = await _context.PermissionCategories.AnyAsync(c => c.Id == permission.CategoryId);

            if (!categoryExists)
            {
                return (false, "Обрану категорію не знайдено.");
            }

            existing.Name = permission.Name;
            existing.Description = permission.Description;
            existing.CategoryId = permission.CategoryId;

            await _context.SaveChangesAsync();

            return (true, string.Empty);
        }

        // Видалення дозволу
        public async Task<(bool Success, string Error)> DeleteAsync(int id)
        {
            var permission = await _context.Permissions.FindAsync(id);

            if (permission == null)
            {
                return (false, "Дозвіл не знайдено.");
            }

            _context.Permissions.Remove(permission);

            await _context.SaveChangesAsync();

            return (true, string.Empty);
        }
    }
}