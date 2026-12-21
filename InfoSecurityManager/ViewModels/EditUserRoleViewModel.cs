using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.ViewModels
{
    public class EditUserRoleViewModel
    {
        public string UserId { get; set; } = string.Empty;

        public string? Email { get; set; }

        public IList<string> CurrentRoles { get; set; } = new List<string>();

        [Required(ErrorMessage = "Оберіть роль")]
        [MinLength(1, ErrorMessage = "Оберіть хоча б одну роль")]
        public List<string> SelectedRoles { get; set; } = new();

        public List<string> AvailableRoles { get; set; } = new();
    }
}
