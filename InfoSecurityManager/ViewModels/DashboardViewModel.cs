namespace InfoSecurityManager.ViewModels.Dashboard
{
    public class DashboardViewModel
    {
        // Загальна статистика
        public int AssetsCount { get; set; }

        public int IncidentsCount { get; set; }

        public int SecurityMeasuresCount { get; set; }

        public int AuditLogsCount { get; set; }

        // Статистика інцидентів
        public int OpenIncidentsCount { get; set; }

        // Статистика заходів безпеки
        public int CompletedMeasuresCount { get; set; }

        public int PlannedMeasuresCount { get; set; }

        public int OverdueMeasuresCount { get; set; }

        public double MeasuresCompletionPercentage { get; set; }
    }
}