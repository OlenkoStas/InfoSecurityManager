
using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.Constants.Enums
{
    public enum AssetStatus
    {
        [Display(Name = "Активний")]
        Active,

        [Display(Name = "Неактивний")]
        Inactive,

        [Display(Name = "На обслуговуванні")]
        UnderMaintenance,

        [Display(Name = "Списаний")]
        Decommissioned
    }
}
