
using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.Constants.Enums
{
    public enum IncidentType
    {
        [Display(Name = "Несанкціонований доступ")]
        UnauthorizedAccess,

        [Display(Name = "Витік інформації")]
        DataLeak,

        [Display(Name = "Шкідливе програмне забезпечення")]
        Malware,

        [Display(Name = "Фішинг")]
        Phishing,

        [Display(Name = "Порушення доступності")]
        AvailabilityBreach,

        [Display(Name = "Порушення цілісності даних")]
        DataIntegrityBreach,

        [Display(Name = "Відмова обладнання")]
        HardwareFailure,

        [Display(Name = "Порушення політики безпеки")]
        SecurityPolicyViolation,

        [Display(Name = "Інше")]
        Other
    }
}
