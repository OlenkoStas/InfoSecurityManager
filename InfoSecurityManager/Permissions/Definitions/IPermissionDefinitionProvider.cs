namespace InfoSecurityManager.Permissions.Definitions
{
    public interface IPermissionDefinitionProvider
    {
        IEnumerable<PermissionCategoryDefinition> GetCategories();

        IEnumerable<PermissionDefinition> GetPermissions();
    }
}