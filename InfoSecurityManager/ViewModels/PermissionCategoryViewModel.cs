
using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.ViewModels
{
    public class PermissionCategoryViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введіть код категорії.")]
        [StringLength(100)]
        [Display(Name = "Код")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть назву категорії.")]
        [StringLength(150)]
        [Display(Name = "Назва категорії")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Опис")]
        public string? Description { get; set; }

        [Display(Name = "Порядок відображення")]
        public int SortOrder { get; set; }

        public int PermissionsCount { get; set; }
    }
}
