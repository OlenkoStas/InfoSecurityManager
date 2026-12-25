using System.ComponentModel.DataAnnotations;

namespace InfoSecurityManager.Constants.Enums
{
    public enum IncidentStatus
    {
        [Display(Name = "Новий")]
        New,

        [Display(Name = "В роботі")]
        InProgress,

        [Display(Name = "На розгляді")]
        UnderReview,

        [Display(Name = "Закритий")]
        Closed
    }
}