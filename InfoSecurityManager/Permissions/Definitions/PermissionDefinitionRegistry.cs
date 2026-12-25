
namespace InfoSecurityManager.Permissions.Definitions
{
    public class PermissionDefinitionRegistry
    {
        private readonly IReadOnlyList<PermissionCategoryDefinition> _categories;
        private readonly IReadOnlyList<PermissionDefinition> _permissions;

        public PermissionDefinitionRegistry(IEnumerable<IPermissionDefinitionProvider> providers)
        {
            var providerList = providers.ToList();

            var categories = providerList
                .SelectMany(provider => provider.GetCategories())
                .ToList();

            var permissions = providerList
                .SelectMany(provider => provider.GetPermissions())
                .ToList();

            var duplicateCategoryCodes = categories
                .GroupBy(category => category.Code, StringComparer.OrdinalIgnoreCase)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key)
                .ToList();

            if (duplicateCategoryCodes.Count > 0)
            {
                throw new InvalidOperationException($"Виявлено дублікати кодів категорій дозволів: {string.Join(", ", duplicateCategoryCodes)}");
            }

            var duplicatePermissionCodes = permissions
                .GroupBy(permission => permission.Code, StringComparer.OrdinalIgnoreCase)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key)
                .ToList();

            if (duplicatePermissionCodes.Count > 0)
            {
                throw new InvalidOperationException($"Виявлено дублікати кодів дозволів: {string.Join(", ", duplicatePermissionCodes)}");
            }

            var categoryCodes = categories
                .Select(category => category.Code)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var invalidPermissions = permissions
                .Where(permission => !categoryCodes.Contains(permission.CategoryCode))
                .Select(permission => permission.Code)
                .ToList();

            if (invalidPermissions.Count > 0)
            {
                throw new InvalidOperationException($"Для дозволів не знайдено відповідні категорії: {string.Join(", ", invalidPermissions)}");
            }

            _categories = categories.AsReadOnly();
            _permissions = permissions.AsReadOnly();
        }

        public IReadOnlyList<PermissionCategoryDefinition> GetCategories()
        {
            return _categories;
        }

        public IReadOnlyList<PermissionDefinition> GetPermissions()
        {
            return _permissions;
        }
    }
}
