
using InfoSecurityManager.Data;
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
        return View(await _context.AuditLogs.AsNoTracking().OrderDescending().ToListAsync());
    }

    // GET: AUDITLOGS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var auditlog = await _context.AuditLogs.FirstOrDefaultAsync(m => m.Id == id);
        if (auditlog == null)
        {
            return NotFound();
        }

        return View(auditlog);
    }
}
