
using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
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

    // GET: SECURITYMEASURES
    public async Task<IActionResult> Index()
    {
        return View(await _context.SecurityMeasures.ToListAsync());
    }

    // GET: SECURITYMEASURES/Details/5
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

    // GET: SECURITYMEASURES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SECURITYMEASURES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Description,MeasureType,Status,PlannedDate,CompletedDate,ResponsiblePerson")] SecurityMeasure securitymeasure)
    {
        if (ModelState.IsValid)
        {
            _context.Add(securitymeasure);
            await _context.SaveChangesAsync();
            await _auditService.LogAsync("Створення заходу безпеки", $"Створення заходу безпеки: {securitymeasure.Name} (ID: {securitymeasure.Id})");
            return RedirectToAction(nameof(Index));
        }
        return View(securitymeasure);
    }

    // GET: SECURITYMEASURES/Edit/5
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

    // POST: SECURITYMEASURES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Description,MeasureType,Status,PlannedDate,CompletedDate,ResponsiblePerson")] SecurityMeasure securitymeasure)
    {
        if (id != securitymeasure.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(securitymeasure);
                await _context.SaveChangesAsync();
                await _auditService.LogAsync("Редагування заходу безпеки", $"Редагування заходу безпеки: {securitymeasure.Name} (ID: {securitymeasure.Id})");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SecurityMeasureExists(securitymeasure.Id))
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
        return View(securitymeasure);
    }

    // GET: SECURITYMEASURES/Delete/5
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

    // POST: SECURITYMEASURES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var securitymeasure = await _context.SecurityMeasures.FindAsync(id);

        if (securitymeasure != null)
        {
            _context.SecurityMeasures.Remove(securitymeasure);

            await _context.SaveChangesAsync();

            await _auditService.LogAsync("Видалення заходу безпеки", $"Видалення заходу безпеки: {securitymeasure.Name} (ID: {securitymeasure.Id})");
        }

        return RedirectToAction(nameof(Index));
    }

    private bool SecurityMeasureExists(int? id)
    {
        return _context.SecurityMeasures.Any(e => e.Id == id);
    }
}
