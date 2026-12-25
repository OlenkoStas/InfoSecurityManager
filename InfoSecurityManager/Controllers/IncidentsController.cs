
using InfoSecurityManager.Constants.Enums;
using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
using InfoSecurityManager.Permissions.Definitions;
using InfoSecurityManager.Permissions.Modules.Incidents;
using InfoSecurityManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        return View(await _context.Incidents.ToListAsync());
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(IncidentPermissionCode.INCIDENTS_VIEW))]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var incident = await _context.Incidents.FirstOrDefaultAsync(m => m.Id == id);
        if (incident == null)
        {
            return NotFound();
        }

        return View(incident);
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(IncidentPermissionCode.INCIDENTS_CREATE))]
    public IActionResult Create()
    {
        return View();
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(IncidentPermissionCode.INCIDENTS_CREATE))]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,Description,IncidentType,Severity,Status,DetectedAt,ResolvedAt,ReportedBy")] Incident incident)
    {
        if (!Enum.IsDefined(typeof(IncidentStatus), incident.Status))
        {
            ModelState.AddModelError(nameof(incident.Status), "Вибрано некоректний статус інциденту.");
        }

        if (ModelState.IsValid && (incident.AssetId == null || await _context.Assets.AnyAsync(a => a.Id == incident.AssetId)))
        {
            _context.Add(incident);
            await _context.SaveChangesAsync();

            await _auditService.LogAsync("Створення інциденту", $"Створено інцидент: {incident.Title} (ID: {incident.Id})");

            return RedirectToAction(nameof(Index));
        }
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
        return View(incident);
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(IncidentPermissionCode.INCIDENTS_EDIT))]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Title,Description,IncidentType,Severity,Status,DetectedAt,ResolvedAt,ReportedBy,AssetId")] Incident incident)
    {
        if (id != incident.Id)
        {
            return NotFound();
        }

        if (!Enum.IsDefined(typeof(IncidentStatus), incident.Status))
        {
            ModelState.AddModelError(nameof(incident.Status), "Вибрано некоректний статус інциденту.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(incident);
                await _context.SaveChangesAsync();

                await _auditService.LogAsync("Редагування інциденту", $"Змінено інцидент: {incident.Title} (ID: {incident.Id})");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IncidentExists(incident.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(incident);
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(IncidentPermissionCode.INCIDENTS_DELETE))]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var incident = await _context.Incidents.FirstOrDefaultAsync(m => m.Id == id);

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
        var incident = await _context.Incidents.FindAsync(id);
        if (incident != null)
        {
            _context.Incidents.Remove(incident);

            await _context.SaveChangesAsync();

            await _auditService.LogAsync("Видалення інциденту", $"Видалено інцидент: {incident.Title} (ID: {incident.Id})");
        }

        return RedirectToAction(nameof(Index));
    }

    private bool IncidentExists(int? id)
    {
        return _context.Incidents.Any(e => e.Id == id);
    }
}
