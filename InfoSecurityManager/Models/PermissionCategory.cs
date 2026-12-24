using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.Models
{
    public class PermissionCategory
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

        public int SortOrder { get; set; }

        public ICollection<Permission> Permissions { get; set; } = new List<Permission>();
    }
}
