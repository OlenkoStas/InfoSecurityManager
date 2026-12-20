
using InfoSecurityManager.Constants;
using InfoSecurityManager.Data;
using InfoSecurityManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = nameof(SystemRoles.Administrator))]
public class AuditLogsController : Controller
{
    private readonly ApplicationDbContext _dbContext;
    private readonly AuditIntegrityService _integrityService;

    public AuditLogsController(ApplicationDbContext context, AuditIntegrityService integrityService)
    {
        _dbContext = context;
        _integrityService = integrityService;
    }

    // GET: AUDITLOGS
    public async Task<IActionResult> Index()
    {
        return View(await _dbContext.AuditLogs.AsNoTracking().OrderDescending().ToListAsync());
    }

    // GET: AUDITLOGS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var auditlog = await _dbContext.AuditLogs.FirstOrDefaultAsync(m => m.Id == id);
        if (auditlog == null)
        {
            return NotFound();
        }

        return View(auditlog);
    }
    // GET: AuditLogs/VerifyIntegrity
    public async Task<IActionResult> VerifyIntegrity()
    {
        return View(await _integrityService.VerifyAsync());
    }
}
