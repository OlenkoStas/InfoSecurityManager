using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.Models
{
    /// <summary>
    /// Призначена для реєстрації та збереження інформації про дії користувачів у програмному забезпеченні.
    /// Забезпечує формування журналу подій, що дозволяє відстежувати операції створення, редагування та видалення даних,
    /// визначати користувача, який виконав відповідну дію, а також фіксувати дату, час та додаткову інформацію про подію.
    /// </summary>
    public class AuditLog
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Action { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Details { get; set; }

        [StringLength(150)]
        public string? UserName { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [StringLength(50)]
        public string? IpAddress { get; set; }
        /// <summary>
        /// Хеш попереднього запису в журналі аудиту.
        /// </summary>
        [StringLength(64)]
        public string? PreviousHash { get; set; }

        /// <summary>
        /// Контрольний хеш поточного запису.
        /// </summary>
        [StringLength(64)]
        public string? Hash { get; set; }
    }
}
