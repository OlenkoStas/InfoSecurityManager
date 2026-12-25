using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.Constants.Enums
{
    public enum SecurityMeasureStatus
    {
        [Display(Name = "Заплановано")]
        Planned,

        [Display(Name = "У процесі")]
        InProgress,

        [Display(Name = "Виконано")]
        Completed,

        [Display(Name = "Скасовано")]
        Cancelled
    }
}