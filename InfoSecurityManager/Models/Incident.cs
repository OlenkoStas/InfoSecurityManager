using InfoSecurityManager.Constants.Enums;
using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.Models
{
    /// <summary>
    /// Призначена для обліку, опису та контролю інцидентів інформаційної безпеки, 
    /// які можуть виникати під час експлуатації інформаційних систем.
    /// 
    /// Дозволяє реєструвати виявлені інциденти, визначати їхній тип і рівень критичності, відстежувати поточний статус обробки,
    /// фіксувати дату виявлення та дату усунення. Також модель передбачає можливість пов'язати інцидент із відповідним
    /// інформаційним активом.
    /// </summary>
    public class Incident
    {
        public int Id { get; set; }

        /// <summary>
        /// Назва інциденту
        /// </summary>
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Детальний опис
        /// </summary>
        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Тип інциденту
        /// </summary>
        [Required]
        [StringLength(50)]
        public string IncidentType { get; set; } = string.Empty;

        /// <summary>
        /// Рівень критичності
        /// </summary>
        [Required]
        [StringLength(30)]
        public string Severity { get; set; } = "Низький";

        /// <summary>
        /// Стан опрацювання
        /// </summary>
        public IncidentStatus Status { get; set; } = IncidentStatus.New;

        /// <summary>
        /// Дата виявлення
        /// </summary>
        public DateTime DetectedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Дата усунення
        /// </summary>
        public DateTime? ResolvedAt { get; set; }

        /// <summary>
        /// Хто повідомив
        /// </summary>
        [StringLength(150)]
        public string? ReportedBy { get; set; }

        public int? AssetId { get; set; }

        public Asset? Asset { get; set; }
    }
}
