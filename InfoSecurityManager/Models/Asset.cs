using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.Models
{
    public class Asset
    {
        public int Id { get; set; }

        /// <summary>
        /// Назва активу
        /// </summary>
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Опис
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Категорія
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Category { get; set; }=string.Empty;

        /// <summary>
        /// Рівень конфіденційності
        /// </summary>
        [Required]
        [StringLength(30)]
        public string ConfidentalityLevel { get; set; } = "Загальний";

        /// <summary>
        /// Поточний стан
        /// </summary>
        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Активний";

        /// <summary>
        /// Дата створення запису
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
