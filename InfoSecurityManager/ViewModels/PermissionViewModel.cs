using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.ViewModels
{
    public class PermissionViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введіть код дозволу.")]
        [StringLength(100)]
        [Display(Name = "Код")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть назву дозволу.")]
        [StringLength(150)]
        [Display(Name = "Назва дозволу")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Опис")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Оберіть категорію.")]
        [Display(Name = "Категорія")]
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public List<PermissionCategoryOptionViewModel> Categories { get; set; } = new();
    }

    public class PermissionCategoryOptionViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}