
using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Administrator")]
public class AuditLogsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AuditLogsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: AUDITLOGS
    public async Task<IActionResult> Index()
    {
        return View(await _context.AuditLogs.ToListAsync());
    }

    // GET: AUDITLOGS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var auditlog = await _context.AuditLogs
            .FirstOrDefaultAsync(m => m.Id == id);
        if (auditlog == null)
        {
            return NotFound();
        }

        return View(auditlog);
    }
    /*
        // GET: AUDITLOGS/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: AUDITLOGS/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Action,Details,UserName,Timestamp,IpAddress")] AuditLog auditlog)
        {
            if (ModelState.IsValid)
            {
                _context.Add(auditlog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(auditlog);
        }

        // GET: AUDITLOGS/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var auditlog = await _context.AuditLogs.FindAsync(id);
            if (auditlog == null)
            {
                return NotFound();
            }
            return View(auditlog);
        }

        // POST: AUDITLOGS/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("Id,Action,Details,UserName,Timestamp,IpAddress")] AuditLog auditlog)
        {
            if (id != auditlog.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(auditlog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AuditLogExists(auditlog.Id))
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
            return View(auditlog);
        }

        // GET: AUDITLOGS/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var auditlog = await _context.AuditLogs
                .FirstOrDefaultAsync(m => m.Id == id);
            if (auditlog == null)
            {
                return NotFound();
            }

            return View(auditlog);
        }

        // POST: AUDITLOGS/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var auditlog = await _context.AuditLogs.FindAsync(id);
            if (auditlog != null)
            {
                _context.AuditLogs.Remove(auditlog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AuditLogExists(int? id)
        {
            return _context.AuditLogs.Any(e => e.Id == id);
        }*/
}
