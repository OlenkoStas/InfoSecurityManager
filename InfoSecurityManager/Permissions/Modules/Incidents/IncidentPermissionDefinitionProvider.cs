
using InfoSecurityManager.Permissions.Definitions;

namespace InfoSecurityManager.Permissions.Modules.Incidents
{
    public class IncidentPermissionDefinitionProvider : IPermissionDefinitionProvider
    {
        public IEnumerable<PermissionCategoryDefinition> GetCategories()
        {
            return new[]
            {
                new PermissionCategoryDefinition(
                    "INCIDENTS_MANAGEMENT",
                    "Керування інцидентами",
                    "Дозволи для перегляду та керування інцидентами інформаційної безпеки.",
                    2)
            };
        }

        public IEnumerable<PermissionDefinition> GetPermissions()
        {
            return new[]
            {
                new PermissionDefinition(
                    IncidentPermissionCode.INCIDENTS_VIEW.ToString(),
                    "Перегляд інцидентів",
                    "Дозвіл на перегляд журналу інцидентів.",
                    "INCIDENTS_MANAGEMENT"),

                new PermissionDefinition(
                    IncidentPermissionCode.INCIDENTS_CREATE.ToString(),
                    "Створення інцидентів",
                    "Дозвіл на створення нових інцидентів.",
                    "INCIDENTS_MANAGEMENT"),

                new PermissionDefinition(
                    IncidentPermissionCode.INCIDENTS_EDIT.ToString(),
                    "Редагування інцидентів",
                    "Дозвіл на редагування інформації про інциденти.",
                    "INCIDENTS_MANAGEMENT"),

                new PermissionDefinition(
                    IncidentPermissionCode.INCIDENTS_DELETE.ToString(),
                    "Видалення інцидентів",
                    "Дозвіл на видалення інцидентів.",
                    "INCIDENTS_MANAGEMENT"),

                new PermissionDefinition(
                    IncidentPermissionCode.INCIDENTS_CHANGE_STATUS.ToString(),
                    "Зміна статусу інцидентів",
                    "Дозвіл на зміну статусу інцидентів.",
                    "INCIDENTS_MANAGEMENT"),

                new PermissionDefinition(
                    IncidentPermissionCode.INCIDENTS_ASSIGN.ToString(),
                    "Призначення відповідального",
                    "Дозвіл на призначення відповідальних за інциденти.",
                    "INCIDENTS_MANAGEMENT"),

                new PermissionDefinition(
                    IncidentPermissionCode.INCIDENTS_EXPORT.ToString(),
                    "Експорт інцидентів",
                    "Дозвіл на експорт даних про інциденти.",
                    "INCIDENTS_MANAGEMENT")
            };
        }
    }
}
