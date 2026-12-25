
using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.Constants.Enums
{
    public enum ConfidentialityLevel
    {
        [Display(Name = "Загальний")]
        Public,

        [Display(Name = "Для службового користування")]
        Internal,

        [Display(Name = "Конфіденційний")]
        Confidential,

        [Display(Name = "Таємний")]
        Secret
    }
}
