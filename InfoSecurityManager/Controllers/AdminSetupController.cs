using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
using InfoSecurityManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace InfoSecurityManager.Controllers
{
    [AllowAnonymous]
    public class AdminSetupController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly AuditService _auditService;

        public AdminSetupController(UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext dbContext,
            IConfiguration configuration,
            AuditService auditService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = dbContext;
            _configuration = configuration;
            _auditService = auditService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var admin = await _userManager.GetUsersInRoleAsync("Адміністратор"); //TODO change to table or enum

            if (admin.Count > 0)
                return NotFound();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(AdminSetupViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var configuredSecret = _configuration["AdminSetup:SecretKey"];

            if (string.IsNullOrWhiteSpace(configuredSecret))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Секретний ключ не налаштований.");

                return View(model);
            }

            var expectedBytes = Encoding.UTF8.GetBytes(configuredSecret);
            var providedBytes = Encoding.UTF8.GetBytes(model.SecretKey);

            if (!CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes))
            {
                ModelState.AddModelError(string.Empty, "Неправильний секретний ключ.");

                return View(model);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var administrators = await _userManager.GetUsersInRoleAsync("Administrator");

            if (administrators.Count > 0)
                return NotFound();

            if (!await _roleManager.RoleExistsAsync("Administrator"))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Роль Administrator не знайдена.");

                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Користувача з такою електронною адресою не знайдено.");

                return View(model);
            }

            var result = await _userManager.AddToRoleAsync(user, "Administrator");

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }

            await _auditService.LogAsync("Призначення першого адміністратора", $"Користувачу {user.Email} призначено роль Administrator.", "Початкове налаштування системи");

            await transaction.CommitAsync();

            TempData["SuccessMessage"] = "Першого адміністратора успішно призначено.";

            return RedirectToAction("Index", "Dashboard");
        }

    }
}
