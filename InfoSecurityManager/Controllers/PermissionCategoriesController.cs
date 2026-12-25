using InfoSecurityManager.Constants.Enums;
using InfoSecurityManager.Models;
using InfoSecurityManager.Services;
using InfoSecurityManager.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InfoSecurityManager.Controllers
{
    [Authorize(Roles = nameof(SystemRoles.Administrator))]
    public class PermissionCategoriesController : Controller
    {
        private readonly PermissionCategoryService _categoryService;

        public PermissionCategoriesController(PermissionCategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // Список категорій
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAsync();

            var model = categories.Select(c =>
                new PermissionCategoryViewModel
                {
                    Id = c.Id,
                    Code = c.Code,
                    Name = c.Name,
                    Description = c.Description,
                    SortOrder = c.SortOrder,
                    PermissionsCount = c.Permissions.Count
                }).ToList();

            return View(model);
        }

        // Створення категорії
        [HttpGet]
        public IActionResult Create()
        {
            return View(new PermissionCategoryViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PermissionCategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingCategory = await _categoryService.GetByIdAsync(model.Id);

            if (existingCategory == null)
            {
                return NotFound();
            }

            var category = new PermissionCategory
            {
                Code = existingCategory.Code,
                Name = model.Name.Trim(),
                Description = model.Description?.Trim(),
                SortOrder = model.SortOrder
            };

            var result = await _categoryService.CreateAsync(category);

            if (!result.Success)
            {
                ModelState.AddModelError(nameof(model.Code), result.Error);
                return View(model);
            }

            TempData["Success"] = "Категорію успішно створено.";

            return RedirectToAction(nameof(Index));
        }

        // Редагування категорії
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            var model = new PermissionCategoryViewModel
            {
                Id = category.Id,
                Code = category.Code,
                Name = category.Name,
                Description = category.Description,
                SortOrder = category.SortOrder,
                PermissionsCount = category.Permissions.Count
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PermissionCategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingCategory = await _categoryService.GetByIdAsync(model.Id);

            if (existingCategory == null)
            {
                return NotFound();
            }

            var category = new PermissionCategory
            {
                Id = existingCategory.Id,
                Code = existingCategory.Code,
                Name = model.Name.Trim(),
                Description = model.Description?.Trim(),
                SortOrder = model.SortOrder
            };

            var result = await _categoryService.UpdateAsync(category);

            if (!result.Success)
            {
                ModelState.AddModelError(nameof(model.Code), result.Error);
                return View(model);
            }

            TempData["Success"] = "Категорію успішно оновлено.";
            return RedirectToAction(nameof(Index));
        }

        // Видалення категорії
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _categoryService.DeleteAsync(id);

            if (!result.Success)
            {
                TempData["Error"] = result.Error;
            }
            else
            {
                TempData["Success"] = "Категорію успішно видалено.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
