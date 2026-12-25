using InfoSecurityManager.Constants.Enums;
using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.Models
{
    /// <summary>
    /// Призначена для планування, обліку та контролю виконання організаційних і технічних заходів, 
    /// спрямованих на забезпечення інформаційної безпеки.
    /// 
    /// Дозволяє зберігати інформацію про заплановані заходи, їхній опис, тип, поточний стан виконання, 
    /// заплановані та фактичні дати виконання, а також відповідальних осіб.
    /// </summary>
    public class SecurityMeasure
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        [StringLength(50)]
        public string MeasureType { get; set; } = string.Empty;

        public SecurityMeasureStatus Status { get; set; } = SecurityMeasureStatus.Planned;

        public DateTime? PlannedDate { get; set; }

        public DateTime? CompletedDate { get; set; }

        [StringLength(150)]
        public string? ResponsiblePerson { get; set; }
    }
}
