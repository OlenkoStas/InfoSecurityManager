
using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.Models
{
    public class Permission
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        // Зовнішній ключ категорії
        public int CategoryId { get; set; }

        // Навігаційна властивість
        public PermissionCategory Category { get; set; } = null!;
    }
}
