
using InfoSecurityManager.Permissions.Definitions;

namespace InfoSecurityManager.Permissions.Modules.AuditLogs
{
    public class AuditLogPermissionDefinitionProvider : IPermissionDefinitionProvider
    {
        public IEnumerable<PermissionCategoryDefinition> GetCategories()
        {
            return new[]
            {
                new PermissionCategoryDefinition(
                    code: "AUDIT_LOGS_MANAGEMENT",
                    name: "Керування журналом аудиту",
                    description: "Дозволи для перегляду журналу аудиту та перевірки його цілісності.",
                    sortOrder: 4)
            };
        }

        public IEnumerable<PermissionDefinition> GetPermissions()
        {
            const string categoryCode = "AUDIT_LOGS_MANAGEMENT";

            return new[]
            {
                new PermissionDefinition(
                    code: nameof(AuditLogPermissionCode.AUDIT_LOGS_VIEW),
                    name: "Перегляд журналу аудиту",
                    description: "Дозволяє переглядати записи журналу аудиту та їх деталі.",
                    categoryCode: categoryCode),

                new PermissionDefinition(
                    code: nameof(AuditLogPermissionCode.AUDIT_LOGS_VERIFY_INTEGRITY),
                    name: "Перевірка цілісності журналу аудиту",
                    description: "Дозволяє перевіряти цілісність і криптографічний ланцюжок записів журналу аудиту.",
                    categoryCode: categoryCode)
            };
        }
    }
}
