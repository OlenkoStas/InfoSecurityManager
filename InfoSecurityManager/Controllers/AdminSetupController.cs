using InfoSecurityManager.Data;
using InfoSecurityManager.Services;
using InfoSecurityManager.ViewModels;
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
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly AuditService _auditService;

        public AdminSetupController(UserManager<ApplicationUser> userManager,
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
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Index()
        {
            if (await IsAdminExist())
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

            if (await IsAdminExist())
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

        private async Task<bool> IsAdminExist()
        {
            return (await _userManager.GetUsersInRoleAsync("Administrator")).Count > 0;
        }
    }
}
