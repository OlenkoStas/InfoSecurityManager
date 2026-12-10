using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.Models
{
    /// <summary>
    /// Призначена для обліку та управління інформаційними активами, які використовуються в організації.
    /// Забезпечує збереження інформації про назву активу, його опис, категорію, рівень конфіденційності та поточний статус.
    /// За допомогою цієї моделі можна вести централізований перелік інформаційних ресурсів, 
    /// контролювати їхній стан і визначати рівень важливості для забезпечення інформаційної безпеки.
    /// </summary>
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
        public string ConfidentialityLevel { get; set; } = "Загальний";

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
