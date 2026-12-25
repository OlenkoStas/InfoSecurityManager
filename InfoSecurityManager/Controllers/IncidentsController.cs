using InfoSecurityManager.Constants.Enums;
using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
using InfoSecurityManager.Permissions.Authorization;
using InfoSecurityManager.Permissions.Definitions;
using InfoSecurityManager.Permissions.Modules.Incidents;
using InfoSecurityManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

[Authorize]
public class IncidentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly AuditService _auditService;

    public IncidentsController(ApplicationDbContext context, AuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(IncidentPermissionCode.INCIDENTS_VIEW))]
    public async Task<IActionResult> Index()
    {
        var incidents = await _context.Incidents
            .AsNoTracking()
            .Include(i => i.Asset)
            .OrderByDescending(i => i.DetectedAt)
            .ToListAsync();

        return View(incidents);
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(IncidentPermissionCode.INCIDENTS_VIEW))]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var incident = await _context.Incidents
            .AsNoTracking()
            .Include(i => i.Asset)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (incident == null)
        {
            return NotFound();
        }

        return View(incident);
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(IncidentPermissionCode.INCIDENTS_CREATE))]
    public async Task<IActionResult> Create()
    {
        await LoadAssetsAsync();

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = PermissionPolicy.Prefix + nameof(IncidentPermissionCode.INCIDENTS_CREATE))]
    public async Task<IActionResult> Create([Bind("Title,Description,IncidentType,Severity,Status,DetectedAt,ResolvedAt,ReportedBy,AssetId")] Incident incident)
    {
        ValidateIncident(incident);

        if (incident.AssetId.HasValue && !await _context.Assets.AnyAsync(a => a.Id == incident.AssetId.Value))
        {
            ModelState.AddModelError(nameof(incident.AssetId), "Вибраний інформаційний актив не існує.");
        }

        if (ModelState.IsValid)
        {
            _context.Incidents.Add(incident);

            await _context.SaveChangesAsync();

            await _auditService.LogAsync("Створення інциденту", $"Створено інцидент: {incident.Title} (ID: {incident.Id})");

            return RedirectToAction(nameof(Index));
        }

        await LoadAssetsAsync(incident.AssetId);

        return View(incident);
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(IncidentPermissionCode.INCIDENTS_EDIT))]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var incident = await _context.Incidents.FindAsync(id);

        if (incident == null)
        {
            return NotFound();
        }

        await LoadAssetsAsync(incident.AssetId);

        return View(incident);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = PermissionPolicy.Prefix + nameof(IncidentPermissionCode.INCIDENTS_EDIT))]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Title,Description,IncidentType,Severity,Status,DetectedAt,ResolvedAt,ReportedBy,AssetId")] Incident incident)
    {
        if (id == null || id != incident.Id)
        {
            return NotFound();
        }

        ValidateIncident(incident);

        if (incident.AssetId.HasValue && !await _context.Assets.AnyAsync(a => a.Id == incident.AssetId.Value))
        {
            ModelState.AddModelError(nameof(incident.AssetId), "Вибраний інформаційний актив не існує.");
        }

        if (ModelState.IsValid)
        {
            var existingIncident = await _context.Incidents.FirstOrDefaultAsync(i => i.Id == incident.Id);

            if (existingIncident == null)
            {
                return NotFound();
            }

            existingIncident.Title = incident.Title;
            existingIncident.Description = incident.Description;
            existingIncident.IncidentType = incident.IncidentType;
            existingIncident.Severity = incident.Severity;
            existingIncident.Status = incident.Status;
            existingIncident.DetectedAt = incident.DetectedAt;
            existingIncident.ResolvedAt = incident.ResolvedAt;
            existingIncident.ReportedBy = incident.ReportedBy;
            existingIncident.AssetId = incident.AssetId;

            await _context.SaveChangesAsync();

            await _auditService.LogAsync("Редагування інциденту", $"Змінено інцидент: {existingIncident.Title} (ID: {existingIncident.Id})");

            return RedirectToAction(nameof(Index));
        }

        await LoadAssetsAsync(incident.AssetId);

        return View(incident);
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(IncidentPermissionCode.INCIDENTS_DELETE))]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var incident = await _context.Incidents.AsNoTracking().Include(i => i.Asset).FirstOrDefaultAsync(i => i.Id == id);

        if (incident == null)
        {
            return NotFound();
        }

        return View(incident);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = PermissionPolicy.Prefix + nameof(IncidentPermissionCode.INCIDENTS_DELETE))]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var incident = await _context.Incidents.FindAsync(id);

        if (incident == null)
        {
            return NotFound();
        }

        _context.Incidents.Remove(incident);

        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Видалення інциденту", $"Видалено інцидент: {incident.Title} (ID: {incident.Id})");

        return RedirectToAction(nameof(Index));
    }

    private void ValidateIncident(Incident incident)
    {
        if (!Enum.IsDefined(typeof(IncidentType), incident.IncidentType))
        {
            ModelState.AddModelError(nameof(incident.IncidentType), "Вибрано некоректний тип інциденту.");
        }

        if (!Enum.IsDefined(typeof(IncidentSeverity), incident.Severity))
        {
            ModelState.AddModelError(nameof(incident.Severity), "Вибрано некоректний рівень критичності.");
        }

        if (!Enum.IsDefined(typeof(IncidentStatus), incident.Status))
        {
            ModelState.AddModelError(nameof(incident.Status), "Вибрано некоректний статус інциденту.");
        }
    }

    private async Task LoadAssetsAsync(int? selectedAssetId = null)
    {
        var assets = await _context.Assets.AsNoTracking().OrderBy(a => a.Name).ToListAsync();

        ViewBag.AssetId = new SelectList(assets, "Id", "Name", selectedAssetId);
    }
}