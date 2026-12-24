using InfoSecurityManager.Permissions.Definitions;

namespace InfoSecurityManager.Permissions.Modules.Users
{
    public class UserPermissionDefinitionProvider : IPermissionDefinitionProvider
    {
        public IEnumerable<PermissionCategoryDefinition> GetCategories()
        {
            return new[]
            {
                new PermissionCategoryDefinition(
                    "USERS_MANAGEMENT",
                    "Керування користувачами",
                    "Дозволи для перегляду та керування обліковими записами користувачів.",
                    1)
            };
        }

        public IEnumerable<PermissionDefinition> GetPermissions()
        {
            return new[]
            {
                new PermissionDefinition(
                    UserPermissionCode.USERS_VIEW.ToString(),
                    "Перегляд облікових записів",
                    "Дозвіл на перегляд облікових записів користувачів системи.",
                    "USERS_MANAGEMENT"),

                new PermissionDefinition(
                    UserPermissionCode.USERS_ROLES_MANAGE.ToString(),
                    "Керування ролями користувачів",
                    "Дозвіл на призначення та зміну ролей користувачів.",
                    "USERS_MANAGEMENT"),

                new PermissionDefinition(
                    UserPermissionCode.USERS_LOCK.ToString(),
                    "Блокування користувачів",
                    "Дозвіл на блокування облікових записів користувачів.",
                    "USERS_MANAGEMENT"),

                new PermissionDefinition(
                    UserPermissionCode.USERS_UNLOCK.ToString(),
                    "Розблокування користувачів",
                    "Дозвіл на розблокування облікових записів користувачів.",
                    "USERS_MANAGEMENT")
            };
        }
    }
}