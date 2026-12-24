
using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
using Microsoft.EntityFrameworkCore;

namespace InfoSecurityManager.Services
{
    public class PermissionCategoryService
    {
        private readonly ApplicationDbContext _dbContext;

        public PermissionCategoryService(ApplicationDbContext context)
        {
            _dbContext = context;
        }

        // Отримання всіх категорій
        public async Task<List<PermissionCategory>> GetAllAsync()
        {
            return await _dbContext.PermissionCategories
                .AsNoTracking()
                .Include(c => c.Permissions)
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();
        }

        // Отримання категорії за ID
        public async Task<PermissionCategory?> GetByIdAsync(int id)
        {
            return await _dbContext.PermissionCategories
                .AsNoTracking()
                .Include(c => c.Permissions)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // Створення категорії
        public async Task<(bool Success, string Error)> CreateAsync(PermissionCategory category)
        {
            bool codeExists = await _dbContext.PermissionCategories.AnyAsync(c => c.Code == category.Code);

            if (codeExists)
            {
                return (false, "Категорія з таким кодом вже існує.");
            }

            _dbContext.PermissionCategories.Add(category);

            await _dbContext.SaveChangesAsync();

            return (true, string.Empty);
        }

        // Редагування категорії
        public async Task<(bool Success, string Error)> UpdateAsync(PermissionCategory category)
        {
            var existing = await _dbContext.PermissionCategories.FindAsync(category.Id);

            if (existing == null)
            {
                return (false, "Категорію не знайдено.");
            }

            bool codeExists = await _dbContext.PermissionCategories.AnyAsync(c =>
                    c.Code == category.Code &&
                    c.Id != category.Id);

            if (codeExists)
            {
                return (false, "Категорія з таким кодом вже існує.");
            }

            existing.Code = category.Code;
            existing.Name = category.Name;
            existing.Description = category.Description;
            existing.SortOrder = category.SortOrder;

            await _dbContext.SaveChangesAsync();

            return (true, string.Empty);
        }

        // Видалення категорії
        public async Task<(bool Success, string Error)> DeleteAsync(int id)
        {
            var category = await _dbContext.PermissionCategories
                .Include(c => c.Permissions)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return (false, "Категорію не знайдено.");
            }

            if (category.Permissions.Any())
            {
                return (false, "Неможливо видалити категорію, яка містить дозволи.");
            }

            _dbContext.PermissionCategories.Remove(category);

            await _dbContext.SaveChangesAsync();

            return (true, string.Empty);
        }
    }
}
