
using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.Constants.Enums
{
    public enum IncidentSeverity
    {
        [Display(Name = "Низький")]
        Low,

        [Display(Name = "Середній")]
        Medium,

        [Display(Name = "Високий")]
        High,

        [Display(Name = "Критичний")]
        Critical
    }
}
