using InfoSecurityManager.Data;
using InfoSecurityManager.Permissions.Definitions;
using InfoSecurityManager.Permissions.Modules.AuditLogs;
using InfoSecurityManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize]
public class AuditLogsController : Controller
{
    private readonly ApplicationDbContext _dbContext;
    private readonly AuditIntegrityService _integrityService;

    public AuditLogsController(ApplicationDbContext context, AuditIntegrityService integrityService)
    {
        _dbContext = context;
        _integrityService = integrityService;
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(AuditLogPermissionCode.AUDIT_LOGS_VIEW))]
    public async Task<IActionResult> Index()
    {
        return View(await _dbContext.AuditLogs.AsNoTracking().OrderDescending().ToListAsync());
    }

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(AuditLogPermissionCode.AUDIT_LOGS_VIEW))]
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

    [Authorize(Policy = PermissionPolicy.Prefix + nameof(AuditLogPermissionCode.AUDIT_LOGS_VERIFY_INTEGRITY))]
    public async Task<IActionResult> VerifyIntegrity()
    {
        return View(await _integrityService.VerifyAsync());
    }
}
