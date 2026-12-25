using InfoSecurityManager.Constants.Enums;
using InfoSecurityManager.Data;
using InfoSecurityManager.ViewModels.Dashboard;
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
            var totalMeasures = await _dbContext.SecurityMeasures.CountAsync();

            var completedMeasures = await _dbContext.SecurityMeasures.CountAsync(m => m.Status == SecurityMeasureStatus.Completed);

            var model = new DashboardViewModel
            {
                AssetsCount = await _dbContext.Assets.CountAsync(),
                IncidentsCount = await _dbContext.Incidents.CountAsync(),
                SecurityMeasuresCount = totalMeasures,
                AuditLogsCount = await _dbContext.AuditLogs.CountAsync(),
                OpenIncidentsCount = await _dbContext.Incidents.CountAsync(i => i.Status != IncidentStatus.Closed),
                CompletedMeasuresCount = completedMeasures,
                PlannedMeasuresCount = await _dbContext.SecurityMeasures.CountAsync(m => m.Status == SecurityMeasureStatus.Planned),
                OverdueMeasuresCount = await _dbContext.SecurityMeasures
                    .CountAsync(m =>
                        m.Status != SecurityMeasureStatus.Completed &&
                        m.Status != SecurityMeasureStatus.Cancelled &&
                        m.PlannedDate.HasValue && 
                        m.PlannedDate.Value < DateTime.Today),
                MeasuresCompletionPercentage = totalMeasures == 0 ? 0 : Math.Round((double)completedMeasures / totalMeasures * 100, 1)
            };

            return View(model);
        }
    }
}