using InfoSecurityManager.Constants.Enums;
using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
using InfoSecurityManager.Permissions.Definitions;
using InfoSecurityManager.Permissions.Modules.SecurityMeasures;
using InfoSecurityManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize]
public class SecurityMeasuresController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly AuditService _auditService;

    public SecurityMeasuresController(ApplicationDbContext context, AuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(SecurityMeasurePermissionCode.SECURITY_MEASURES_VIEW))]
    public async Task<IActionResult> Index()
    {
        return View(await _context.SecurityMeasures.ToListAsync());
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(SecurityMeasurePermissionCode.SECURITY_MEASURES_VIEW))]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var securitymeasure = await _context.SecurityMeasures
            .FirstOrDefaultAsync(m => m.Id == id);
        if (securitymeasure == null)
        {
            return NotFound();
        }

        return View(securitymeasure);
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(SecurityMeasurePermissionCode.SECURITY_MEASURES_CREATE))]
    public IActionResult Create()
    {
        return View();
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = PermissionPolicy.Prefix + nameof(SecurityMeasurePermissionCode.SECURITY_MEASURES_CREATE))]
    public async Task<IActionResult> Create([Bind("Name,Description,MeasureType,Status,PlannedDate,CompletedDate,ResponsiblePerson")] SecurityMeasure securityMeasure)
    {
        if (!Enum.IsDefined(typeof(SecurityMeasureStatus), securityMeasure.Status))
        {
            ModelState.AddModelError(nameof(securityMeasure.Status), "Вибрано некоректний статус заходу безпеки.");
        }

        if (!ModelState.IsValid)
        {
            return View(securityMeasure);
        }

        _context.SecurityMeasures.Add(securityMeasure);

        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Створення заходу безпеки", $"Створено захід безпеки: {securityMeasure.Name} (ID: {securityMeasure.Id})");

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(SecurityMeasurePermissionCode.SECURITY_MEASURES_EDIT))]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var securitymeasure = await _context.SecurityMeasures.FindAsync(id);
        if (securitymeasure == null)
        {
            return NotFound();
        }
        return View(securitymeasure);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = PermissionPolicy.Prefix + nameof(SecurityMeasurePermissionCode.SECURITY_MEASURES_EDIT))]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Description,MeasureType,Status,PlannedDate,CompletedDate,ResponsiblePerson")] SecurityMeasure securityMeasure)
    {
        if (!Enum.IsDefined(typeof(SecurityMeasureStatus), securityMeasure.Status))
        {
            ModelState.AddModelError(nameof(securityMeasure.Status), "Вибрано некоректний статус заходу безпеки.");
        }

        if (id != securityMeasure.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(securityMeasure);
        }

        var existingMeasure = await _context.SecurityMeasures.FirstOrDefaultAsync(m => m.Id == id);

        if (existingMeasure == null)
        {
            return NotFound();
        }

        existingMeasure.Name = securityMeasure.Name;
        existingMeasure.Description = securityMeasure.Description;
        existingMeasure.MeasureType = securityMeasure.MeasureType;
        existingMeasure.Status = securityMeasure.Status;
        existingMeasure.PlannedDate = securityMeasure.PlannedDate;
        existingMeasure.CompletedDate = securityMeasure.CompletedDate;
        existingMeasure.ResponsiblePerson = securityMeasure.ResponsiblePerson;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Редагування заходу безпеки", $"Відредаговано захід безпеки: {existingMeasure.Name} (ID: {existingMeasure.Id})");

        return RedirectToAction(nameof(Index));
    }


    [Authorize(Policy = PermissionPolicy.Prefix + nameof(SecurityMeasurePermissionCode.SECURITY_MEASURES_DELETE))]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var securitymeasure = await _context.SecurityMeasures
            .FirstOrDefaultAsync(m => m.Id == id);
        if (securitymeasure == null)
        {
            return NotFound();
        }

        return View(securitymeasure);
    }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = PermissionPolicy.Prefix + nameof(SecurityMeasurePermissionCode.SECURITY_MEASURES_DELETE))]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var securityMeasure = await _context.SecurityMeasures.FirstOrDefaultAsync(m => m.Id == id);

        if (securityMeasure == null)
        {
            return NotFound();
        }

        _context.SecurityMeasures.Remove(securityMeasure);

        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Видалення заходу безпеки", $"Видалено захід безпеки: {securityMeasure.Name} (ID: {securityMeasure.Id})");

        return RedirectToAction(nameof(Index));
    }

}
