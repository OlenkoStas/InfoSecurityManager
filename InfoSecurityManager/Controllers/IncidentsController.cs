
using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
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

    // GET: INCIDENTS
    public async Task<IActionResult> Index()
    {
        return View(await _context.Incidents.ToListAsync());
    }

    // GET: INCIDENTS/Details/5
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

    // GET: INCIDENTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: INCIDENTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,Description,IncidentType,Severity,Status,DetectedAt,ResolvedAt,ReportedBy,AssetId")] Incident incident)
    {
        if (ModelState.IsValid && IncidentExists(incident.AssetId))
        {
            _context.Add(incident);
            await _context.SaveChangesAsync();

            await _auditService.LogAsync("Створення інциденту", $"Створено інцидент: {incident.Title} (ID: {incident.Id})");

            return RedirectToAction(nameof(Index));
        }
        return View(incident);
    }

    // GET: INCIDENTS/Edit/5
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

    // POST: INCIDENTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Title,Description,IncidentType,Severity,Status,DetectedAt,ResolvedAt,ReportedBy,AssetId")] Incident incident)
    {
        if (id != incident.Id)
        {
            return NotFound();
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

    // GET: INCIDENTS/Delete/5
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

    // POST: INCIDENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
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
