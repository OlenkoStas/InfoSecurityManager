
using InfoSecurityManager.Constants;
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

        public async Task<IActionResult> Index()
        {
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
                SelectedRole = roles.FirstOrDefault() ?? nameof(SystemRoles.User)
            };

            return View(model);
        }

        // POST: Users/EditRole
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRole(EditUserRoleViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user == null)
                return NotFound();

            var allowedRoles = await _roleManager.Roles.ToListAsync();

            if (!allowedRoles.Any(role => role.Name == model.SelectedRole))
            {
                ModelState.AddModelError(
                    nameof(model.SelectedRole),
                    "Вибрана роль недопустима.");

                return View(model);
            }

            if (!await _roleManager.RoleExistsAsync(model.SelectedRole))
            {
                ModelState.AddModelError(
                    nameof(model.SelectedRole),
                    "Така роль не існує.");

                return View(model);
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            if (currentRoles.Contains(model.SelectedRole))
                return RedirectToAction(nameof(Index));

            // Захист від видалення останнього адміністратора
            if (currentRoles.Contains(nameof(SystemRoles.Administrator)) &&
                model.SelectedRole != nameof(SystemRoles.Administrator))
            {
                var administrators = await _userManager.GetUsersInRoleAsync(nameof(SystemRoles.Administrator));

                if (administrators.Count <= 1)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Неможливо змінити роль останнього адміністратора.");

                    model.CurrentRoles = currentRoles.ToList();
                    return View(model);
                }
            }

            var addResult = await _userManager.AddToRoleAsync(
                user, model.SelectedRole);

            if (!addResult.Succeeded)
            {
                foreach (var error in addResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                model.CurrentRoles = currentRoles.ToList();
                return View(model);
            }

            var removeResult = await _userManager.RemoveFromRolesAsync(
                user, currentRoles);

            if (!removeResult.Succeeded)
            {
                await _userManager.RemoveFromRoleAsync(
                    user, model.SelectedRole);

                foreach (var error in removeResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                model.CurrentRoles = currentRoles.ToList();
                return View(model);
            }

            await _auditService.LogAsync(
                "Зміна ролі користувача",
                $"Для користувача {user.Email} змінено роль: " +
                $"{string.Join(", ", currentRoles)} → {model.SelectedRole}.");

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
                await _auditService.LogAsync("Блокування користувача",$"Заблоковано обліковий запис {user.Email}.");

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
                await _auditService.LogAsync("Розблокування користувача",$"Розблоковано обліковий запис {user.Email}.");

                TempData["Success"] = $"Користувача {user.Email} розблоковано.";
            }
            else
            {
                TempData["Error"] = "Не вдалося розблокувати користувача.";
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
