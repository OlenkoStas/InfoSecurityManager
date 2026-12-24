using InfoSecurityManager.Permissions.Definitions;

namespace InfoSecurityManager.Permissions.Modules.SecurityMeasures
{
    public class SecurityMeasurePermissionDefinitionProvider : IPermissionDefinitionProvider
    {
        public IEnumerable<PermissionCategoryDefinition> GetCategories()
        {
            return new[]
            {
                new PermissionCategoryDefinition(
                    code: "SECURITY_MEASURES_MANAGEMENT",
                    name: "Керування заходами безпеки",
                    description: "Дозволи для перегляду та керування заходами безпеки.",
                    sortOrder: 3)
            };
        }

        public IEnumerable<PermissionDefinition> GetPermissions()
        {
            const string categoryCode = "SECURITY_MEASURES_MANAGEMENT";

            return new[]
            {
                new PermissionDefinition(
                    code: nameof(SecurityMeasurePermissionCode.SECURITY_MEASURES_VIEW),
                    name: "Перегляд заходів безпеки",
                    description: "Дозволяє переглядати заходи безпеки.",
                    categoryCode: categoryCode),

                new PermissionDefinition(
                    code: nameof(SecurityMeasurePermissionCode.SECURITY_MEASURES_CREATE),
                    name: "Створення заходів безпеки",
                    description: "Дозволяє створювати заходи безпеки.",
                    categoryCode: categoryCode),

                new PermissionDefinition(
                    code: nameof(SecurityMeasurePermissionCode.SECURITY_MEASURES_EDIT),
                    name: "Редагування заходів безпеки",
                    description: "Дозволяє редагувати заходи безпеки.",
                    categoryCode: categoryCode),

                new PermissionDefinition(
                    code: nameof(SecurityMeasurePermissionCode.SECURITY_MEASURES_DELETE),
                    name: "Видалення заходів безпеки",
                    description: "Дозволяє видаляти заходи безпеки.",
                    categoryCode: categoryCode)
            };
        }
    }
}