
using InfoSecurityManager.Constants.Enums;
using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
using InfoSecurityManager.Permissions.Definitions;
using InfoSecurityManager.Permissions.Modules.Assets;
using InfoSecurityManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


[Authorize]
public class AssetsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly AuditService _auditService;

    public AssetsController(ApplicationDbContext context, AuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(AssetPermissionCode.ASSETS_VIEW))]
    public async Task<IActionResult> Index()
    {
        return View(await _context.Assets.AsNoTracking().ToListAsync());
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(AssetPermissionCode.ASSETS_VIEW))]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var asset = await _context.Assets.FirstOrDefaultAsync(m => m.Id == id);
        if (asset == null)
        {
            return NotFound();
        }

        return View(asset);
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(AssetPermissionCode.ASSETS_CREATE))]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = PermissionPolicy.Prefix + nameof(AssetPermissionCode.ASSETS_CREATE))]
    public async Task<IActionResult> Create([Bind("Name,Description,Category,ConfidentialityLevel,Status")] Asset asset)
    {
        if (!Enum.IsDefined(typeof(AssetStatus), asset.Status))
        {
            ModelState.AddModelError(nameof(asset.Status), "Вибрано некоректний статус активу.");
        }

        if (!Enum.IsDefined(typeof(ConfidentialityLevel), asset.ConfidentialityLevel))
        {
            ModelState.AddModelError(nameof(asset.ConfidentialityLevel), "Вибрано некоректний рівень конфіденційності активу.");
        }

        if (ModelState.IsValid)
        {
            asset.CreatedAt = DateTime.UtcNow;

            _context.Add(asset);

            await _context.SaveChangesAsync();

            await _auditService.LogAsync("Створення активу", $"Створено актив: {asset.Name} (ID: {asset.Id})");

            return RedirectToAction(nameof(Index));
        }

        return View(asset);
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(AssetPermissionCode.ASSETS_EDIT))]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var asset = await _context.Assets.FindAsync(id);
        if (asset == null)
        {
            return NotFound();
        }
        return View(asset);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = PermissionPolicy.Prefix + nameof(AssetPermissionCode.ASSETS_EDIT))]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Description,Category,ConfidentialityLevel,Status")] Asset model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (!Enum.IsDefined(typeof(AssetStatus), model.Status))
        {
            ModelState.AddModelError(nameof(model.Status), "Вибрано некоректний статус активу.");
        }

        if (!Enum.IsDefined(typeof(ConfidentialityLevel), model.ConfidentialityLevel))
        {
            ModelState.AddModelError(nameof(model.ConfidentialityLevel), "Вибрано некоректний рівень конфіденційності активу.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var asset = await _context.Assets.FindAsync(id);

        if (asset == null)
        {
            return NotFound();
        }

        asset.Name = model.Name;
        asset.Description = model.Description;
        asset.Category = model.Category;
        asset.ConfidentialityLevel = model.ConfidentialityLevel;
        asset.Status = model.Status;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Редагування активу", $"Змінено актив: {asset.Name} (ID: {asset.Id})");

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(AssetPermissionCode.ASSETS_DELETE))]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var asset = await _context.Assets.FirstOrDefaultAsync(m => m.Id == id);
        if (asset == null)
        {
            return NotFound();
        }

        return View(asset);
    }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = PermissionPolicy.Prefix + nameof(AssetPermissionCode.ASSETS_DELETE))]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var asset = await _context.Assets.FindAsync(id);

        if (asset == null)
        {
            return NotFound();
        }

        var assetId = asset.Id;
        var assetName = asset.Name;

        _context.Assets.Remove(asset);

        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Видалення активу", $"Видалено актив: {assetName} (ID: {assetId})");

        return RedirectToAction(nameof(Index));
    }

}
