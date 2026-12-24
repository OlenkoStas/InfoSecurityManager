namespace InfoSecurityManager.Permissions.Definitions
{
    public class PermissionDefinitionRegistry
    {
        private readonly IEnumerable<IPermissionDefinitionProvider> _providers;

        public PermissionDefinitionRegistry(IEnumerable<IPermissionDefinitionProvider> providers)
        {
            _providers = providers;
        }

        public IReadOnlyList<PermissionCategoryDefinition> GetCategories()
        {
            return _providers
                .SelectMany(provider => provider.GetCategories())
                .ToList();
        }

        public IReadOnlyList<PermissionDefinition> GetPermissions()
        {
            return _providers
                .SelectMany(provider => provider.GetPermissions())
                .ToList();
        }
    }
}