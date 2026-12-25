using InfoSecurityManager.Constants.Enums;
using InfoSecurityManager.Data;
using InfoSecurityManager.Services;
using InfoSecurityManager.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InfoSecurityManager.Controllers
{
    [Authorize(Roles = nameof(SystemRoles.Administrator))]
    public class RolesController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RolePermissionService _rolePermissionService;

        public RolesController(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, RolePermissionService rolePermissionService)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _rolePermissionService = rolePermissionService;
        }

        #region Role management
        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.AsNoTracking().OrderBy(r => r.Name).ToListAsync();

            var model = new List<RoleViewModel>();

            foreach (var role in roles)
            {
                var users = await _userManager.GetUsersInRoleAsync(role.Name!);

                model.Add(new RoleViewModel
                {
                    Id = role.Id,
                    Name = role.Name!,
                    UsersCount = users.Count
                });
            }

            return View(model);
        }

        // Створення ролі
        [HttpGet]
        public IActionResult Create()
        {
            return View(new RoleCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoleCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _roleManager.RoleExistsAsync(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "Роль із такою назвою вже існує.");
                return View(model);
            }

            var result = await _roleManager.CreateAsync(new IdentityRole(model.Name));

            if (result.Succeeded)
            {
                TempData["Success"] = $"Роль {model.Name} успішно створено.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        // Редагування ролі
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var role = await _roleManager.FindByIdAsync(id);

            if (role == null)
                return NotFound();

            if (IsSystemRole(role.Name!))
            {
                TempData["Error"] = "Системну роль Administrator або User не можна перейменувати.";
                return RedirectToAction(nameof(Index));
            }

            return View(new RoleCreateViewModel
            {
                Id = role.Id,
                Name = role.Name!
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RoleCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (string.IsNullOrWhiteSpace(model.Id))
                return NotFound();

            var role = await _roleManager.FindByIdAsync(model.Id);

            if (role == null)
                return NotFound();

            if (IsSystemRole(role.Name!))
            {
                TempData["Error"] = "Системну роль Administrator або User не можна перейменувати.";
                return RedirectToAction(nameof(Index));
            }

            if (!string.Equals(role.Name, model.Name, StringComparison.OrdinalIgnoreCase) && await _roleManager.RoleExistsAsync(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "Роль із такою назвою вже існує.");
                return View(model);
            }

            role.Name = model.Name;

            var result = await _roleManager.UpdateAsync(role);

            if (result.Succeeded)
            {
                TempData["Success"] = "Назву ролі успішно змінено.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        // Видалення ролі
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var role = await _roleManager.FindByIdAsync(id);

            if (role == null)
                return NotFound();

            if (IsSystemRole(role.Name!))
            {
                TempData["Error"] = "Системні ролі не можна видаляти.";
                return RedirectToAction(nameof(Index));
            }

            var users = await _userManager.GetUsersInRoleAsync(role.Name!);

            if (users.Count > 0)
            {
                TempData["Error"] = "Неможливо видалити роль, якій призначені користувачі.";

                return RedirectToAction(nameof(Index));
            }

            var result = await _roleManager.DeleteAsync(role);

            if (result.Succeeded)
                TempData["Success"] = "Роль успішно видалено.";
            else
                TempData["Error"] = "Не вдалося видалити роль.";

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region RolePermission management
        // Керування дозволами ролі
        [HttpGet]
        public async Task<IActionResult> Permissions(string Id)
        {
            if (string.IsNullOrWhiteSpace(Id))
            {
                return NotFound();
            }

            var model = await _rolePermissionService.GetRolePermissionsAsync(Id);

            if (model == null)
            {
                return NotFound();
            }

            if (IsAdmin(model.RoleName))
            {
                TempData["Error"] = "Для системної ролі Administrator дозволи призначаються автоматично.";

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Permissions(RolePermissionsViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.RoleId))
            {
                return NotFound();
            }

            var role = await _roleManager.FindByIdAsync(model.RoleId);

            if (role == null)
            {
                return NotFound();
            }

            if (IsSystemRole(role.Name!))
            {
                TempData["Error"] = "Неможливо змінювати дозволи системної ролі.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _rolePermissionService.UpdateRolePermissionsAsync(model.RoleId, model.SelectedPermissionCodes ?? new List<string>());

            if (!result.Success)
            {
                TempData["Error"] = result.Error;
                return RedirectToAction(nameof(Permissions), new { id = model.RoleId });
            }

            TempData["Success"] = "Дозволи ролі успішно оновлено.";

            return RedirectToAction(nameof(Permissions), new { id = model.RoleId });
        }
        #endregion


        private bool IsSystemRole(string role)
        {
            var systemRoles = Enum.GetNames(typeof(SystemRoles));

            return systemRoles.Contains(role, StringComparer.OrdinalIgnoreCase);
        }

        private bool IsAdmin(string role)
        {
            return string.Equals(role, SystemRoles.Administrator.ToString(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
