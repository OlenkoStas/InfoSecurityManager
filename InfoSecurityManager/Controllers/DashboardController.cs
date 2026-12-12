using InfoSecurityManager.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InfoSecurityManager.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _dbContext;

        public DashboardController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.AssetsCount = await _dbContext.Assets.CountAsync();

            ViewBag.IncidentsCount = await _dbContext.Incidents.CountAsync();

            ViewBag.SecurityMeasuresCount = await _dbContext.SecurityMeasures.CountAsync();

            ViewBag.AuditLogsCount = await _dbContext.AuditLogs.CountAsync();

            ViewBag.OpenIncidentsCount = await _dbContext.Incidents.CountAsync(i => i.Status != "Закритий");

            return View();
        }
    }
}
