using InfoSecurityManager.Constants.Enums;
using InfoSecurityManager.Models;
using InfoSecurityManager.Services;
using InfoSecurityManager.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InfoSecurityManager.Controllers
{
    [Authorize(Roles = nameof(SystemRoles.Administrator))]
    public class PermissionsController : Controller
    {
        private readonly PermissionService _permissionService;
        private readonly PermissionCategoryService _categoryService;

        public PermissionsController(PermissionService permissionService, PermissionCategoryService categoryService)
        {
            _permissionService = permissionService;
            _categoryService = categoryService;
        }

        // Список дозволів
        public async Task<IActionResult> Index()
        {
            var permissions = await _permissionService.GetAllAsync();

            var model = permissions.Select(p =>
                new PermissionViewModel
                {
                    Id = p.Id,
                    Code = p.Code,
                    Name = p.Name,
                    Description = p.Description,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name
                }).ToList();

            return View(model);
        }

        // Відкриття форми створення
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new PermissionViewModel();

            await LoadCategoriesAsync(model);

            return View(model);
        }

        // Створення дозволу
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PermissionViewModel model)
        {
            await LoadCategoriesAsync(model);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var permission = new Permission
            {
                Code = model.Code.Trim(),
                Name = model.Name.Trim(),
                Description = model.Description?.Trim(),
                CategoryId = model.CategoryId
            };

            var result = await _permissionService.CreateAsync(permission);

            if (!result.Success)
            {
                ModelState.AddModelError(nameof(model.Code), result.Error);
                return View(model);
            }

            TempData["Success"] = "Дозвіл успішно створено.";

            return RedirectToAction(nameof(Index));
        }

        // Відкриття форми редагування
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var permission = await _permissionService.GetByIdAsync(id);

            if (permission == null)
            {
                return NotFound();
            }

            var model = new PermissionViewModel
            {
                Id = permission.Id,
                Code = permission.Code,
                Name = permission.Name,
                Description = permission.Description,
                CategoryId = permission.CategoryId,
                CategoryName = permission.Category.Name
            };

            await LoadCategoriesAsync(model);

            return View(model);
        }

        // Збереження змін
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PermissionViewModel model)
        {
            await LoadCategoriesAsync(model);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingPermission = await _permissionService.GetByIdAsync(model.Id);

            if (existingPermission == null)
            {
                return NotFound();
            }

            var permission = new Permission
            {
                Id = existingPermission.Id,
                Code = existingPermission.Code,
                Name = model.Name.Trim(),
                Description = model.Description?.Trim(),
                CategoryId = model.CategoryId
            };

            var result = await _permissionService.UpdateAsync(permission);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Error);
                return View(model);
            }

            TempData["Success"] = "Дозвіл успішно оновлено.";

            return RedirectToAction(nameof(Index));
        }

        // Видалення дозволу
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _permissionService.DeleteAsync(id);

            if (!result.Success)
            {
                TempData["Error"] = result.Error;
            }
            else
            {
                TempData["Success"] = "Дозвіл успішно видалено.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Завантаження категорій для випадаючого списку
        private async Task LoadCategoriesAsync(PermissionViewModel model)
        {
            var categories = await _categoryService.GetAllAsync();

            model.Categories = categories
                .Select(c => new PermissionCategoryOptionViewModel
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToList();
        }
    }
}