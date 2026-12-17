
using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.ViewModels
{
    public class EditUserRoleViewModel
    {
        public string UserId { get; set; } = string.Empty;

        public string? Email { get; set; }

        public IList<string> CurrentRoles { get; set; } = new List<string>();

        [Required(ErrorMessage = "Необхідно вибрати роль.")]
        [Display(Name = "Нова роль")]
        public string SelectedRole { get; set; } = string.Empty;
    }
}
