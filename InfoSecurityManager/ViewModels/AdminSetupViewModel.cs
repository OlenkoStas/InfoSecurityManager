using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.ViewModels
{
    public class AdminSetupViewModel
    {
        [Required(ErrorMessage = "Вкажіть електронну адресу.")]
        [EmailAddress(ErrorMessage = "Некоректна електронна адреса.")]
        [Display(Name = "Електронна адреса")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть секретний ключ.")]
        [DataType(DataType.Password)]
        [Display(Name = "Секретний ключ")]
        public string SecretKey { get; set; } = string.Empty;
    }
}
