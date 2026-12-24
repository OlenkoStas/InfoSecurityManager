using InfoSecurityManager.Permissions.Definitions;

namespace InfoSecurityManager.Permissions.Modules.Assets
{
    public class AssetPermissionDefinitionProvider : IPermissionDefinitionProvider
    {
        public IEnumerable<PermissionCategoryDefinition> GetCategories()
        {
            return new[]
            {
                new PermissionCategoryDefinition(
                    code: "ASSETS_MANAGEMENT",
                    name: "Керування інформаційними активами",
                    description: "Дозволи для перегляду та керування інформаційними активами.",
                    sortOrder: 1)
            };
        }

        public IEnumerable<PermissionDefinition> GetPermissions()
        {
            const string categoryCode = "ASSETS_MANAGEMENT";

            return new[]
            {
                new PermissionDefinition(
                    code: nameof(AssetPermissionCode.ASSETS_VIEW),
                    name: "Перегляд активів",
                    description: "Дозволяє переглядати інформаційні активи.",
                    categoryCode: categoryCode),

                new PermissionDefinition(
                    code: nameof(AssetPermissionCode.ASSETS_CREATE),
                    name: "Створення активів",
                    description: "Дозволяє створювати нові інформаційні активи.",
                    categoryCode: categoryCode),

                new PermissionDefinition(
                    code: nameof(AssetPermissionCode.ASSETS_EDIT),
                    name: "Редагування активів",
                    description: "Дозволяє редагувати інформаційні активи.",
                    categoryCode: categoryCode),

                new PermissionDefinition(
                    code: nameof(AssetPermissionCode.ASSETS_DELETE),
                    name: "Видалення активів",
                    description: "Дозволяє видаляти інформаційні активи.",
                    categoryCode: categoryCode),

                new PermissionDefinition(
                    code: nameof(AssetPermissionCode.ASSETS_EXPORT),
                    name: "Експорт активів",
                    description: "Дозволяє експортувати інформацію про активи.",
                    categoryCode: categoryCode)
            };
        }
    }
}