
using InfoSecurityManager.Constants;
using InfoSecurityManager.Data;
using InfoSecurityManager.Permissions.Definitions;
using InfoSecurityManager.Permissions.Modules.Users;
using InfoSecurityManager.Services;
using InfoSecurityManager.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InfoSecurityManager.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AuditService _auditService;
        private readonly UserService _userService;

        public UsersController(UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            AuditService auditService,
            UserService userService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _auditService = auditService;
            _userService = userService;
        }

        [Authorize(Policy = PermissionPolicy.Prefix + nameof(UserPermissionCode.USERS_VIEW))]
        public async Task<IActionResult> Index()
        {
            var test = PermissionPolicy.Prefix + nameof(UserPermissionCode.USERS_VIEW);
            return View(await _userService.GetUsersWithRoles());
        }

        [HttpGet]
        public async Task<IActionResult> EditRole(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            var model = new EditUserRoleViewModel
            {
                UserId = user.Id,
                Email = user.Email,
                CurrentRoles = roles.ToList(),
                SelectedRoles = roles.ToList()
            };

            await LoadAvailableRolesAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRole(EditUserRoleViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user == null)
            {
                return NotFound();
            }

            await LoadAvailableRolesAsync(model);

            model.CurrentRoles = (await _userManager.GetRolesAsync(user)).ToList();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var selectedRoles = model.SelectedRoles.Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            // Перевірка існування всіх вибраних ролей
            if (selectedRoles.Any(role => !model.AvailableRoles.Contains(role, StringComparer.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(string.Empty, "Одна або декілька вибраних ролей не існують.");
                return View(model);
            }

            // Перевірка останнього адміністратора
            if (model.CurrentRoles.Contains(nameof(SystemRoles.Administrator)) && !selectedRoles.Contains(nameof(SystemRoles.Administrator), StringComparer.OrdinalIgnoreCase))
            {
                var administrators = await _userManager.GetUsersInRoleAsync(nameof(SystemRoles.Administrator));

                if (administrators.Count <= 1)
                {
                    ModelState.AddModelError(string.Empty, "Неможливо зняти роль останнього адміністратора.");
                    return View(model);
                }
            }

            // Визначаємо, які ролі потрібно додати та видалити
            var rolesToAdd = selectedRoles.Except(model.CurrentRoles, StringComparer.OrdinalIgnoreCase).ToList();

            var rolesToRemove = model.CurrentRoles.Except(selectedRoles, StringComparer.OrdinalIgnoreCase).ToList();

            // Додаємо нові ролі
            if (rolesToAdd.Any())
            {
                var addResult = await _userManager.AddToRolesAsync(user, rolesToAdd);

                if (!addResult.Succeeded)
                {
                    foreach (var error in addResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View(model);
                }
            }

            // Видаляємо ролі, які більше не вибрані
            if (rolesToRemove.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);

                if (!removeResult.Succeeded)
                {
                    // Скасовуємо додавання нових ролей
                    if (rolesToAdd.Any())
                    {
                        await _userManager.RemoveFromRolesAsync(user, rolesToAdd);
                    }

                    foreach (var error in removeResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View(model);
                }
            }

            // Записуємо зміну до журналу аудиту
            if (rolesToAdd.Any() || rolesToRemove.Any())
            {
                await _auditService.LogAsync(
                    "Зміна ролей користувача",
                    $"Користувач: {user.Email}. " +
                    $"Додано: {string.Join(", ", rolesToAdd)}. " +
                    $"Видалено: {string.Join(", ", rolesToRemove)}.");
            }

            return RedirectToAction(nameof(Index));
        }


        // POST: Users/Lock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Lock(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            // Заборона блокування власного облікового запису
            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["Error"] = "Ви не можете заблокувати власний обліковий запис.";
                return RedirectToAction(nameof(Index));
            }

            // Блокування на 100 років
            var lockoutEnd = DateTimeOffset.UtcNow.AddYears(100);

            var result = await _userManager.SetLockoutEndDateAsync(
                user, lockoutEnd);

            if (result.Succeeded)
            {
                await _auditService.LogAsync("Блокування користувача", $"Заблоковано обліковий запис {user.Email}.");

                TempData["Success"] = $"Користувача {user.Email} заблоковано.";
            }
            else
            {
                TempData["Error"] = "Не вдалося заблокувати користувача.";
            }

            return RedirectToAction(nameof(Index));
        }


        // POST: Users/Unlock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unlock(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            var result = await _userManager.SetLockoutEndDateAsync(user, null);

            if (result.Succeeded)
            {
                await _auditService.LogAsync("Розблокування користувача", $"Розблоковано обліковий запис {user.Email}.");

                TempData["Success"] = $"Користувача {user.Email} розблоковано.";
            }
            else
            {
                TempData["Error"] = "Не вдалося розблокувати користувача.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadAvailableRolesAsync(EditUserRoleViewModel model)
        {
            model.AvailableRoles = await _roleManager.Roles
                .AsNoTracking()
                .Where(r => r.Name != null)
                .Select(r => r.Name!)
                .OrderBy(r => r)
                .ToListAsync();
        }

    }
}
