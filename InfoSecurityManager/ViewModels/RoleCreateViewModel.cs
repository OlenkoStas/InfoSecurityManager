
using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.ViewModels
{
    public class RoleCreateViewModel
    {
        public string? Id { get; set; }

        [Required(ErrorMessage = "Введіть назву ролі.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Назва ролі повинна містити від 3 до 100 символів.")]
        [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "Дозволені лише латинські літери, цифри, дефіс та нижнє підкреслення.")]
        [Display(Name = "Назва ролі")]
        public string Name { get; set; } = string.Empty;
    }
}
