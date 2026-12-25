
using InfoSecurityManager.Permissions.Definitions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace InfoSecurityManager.Permissions.Authorization
{
    public class PermissionPolicyProvider : IAuthorizationPolicyProvider
    {
        private readonly DefaultAuthorizationPolicyProvider _fallbackPolicyProvider;
        private readonly PermissionDefinitionRegistry _registry;

        public PermissionPolicyProvider(IOptions<AuthorizationOptions> options, PermissionDefinitionRegistry registry)
        {
            _fallbackPolicyProvider = new DefaultAuthorizationPolicyProvider(options);

            _registry = registry;
        }

        public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            if (policyName.StartsWith(PermissionPolicy.Prefix, StringComparison.OrdinalIgnoreCase))
            {
                var permissionCode = policyName.Substring(PermissionPolicy.Prefix.Length).Trim();

                if (string.IsNullOrWhiteSpace(permissionCode))
                {
                    return Task.FromResult<AuthorizationPolicy?>(null);
                }

                var permissionExists = _registry
                    .GetPermissions()
                    .Any(permission =>
                        string.Equals(
                            permission.Code,
                            permissionCode,
                            StringComparison.OrdinalIgnoreCase));

                if (!permissionExists)
                {
                    return Task.FromResult<AuthorizationPolicy?>(null);
                }

                var policy = new AuthorizationPolicyBuilder()
                    .AddRequirements(new PermissionRequirement(permissionCode))
                    .Build();

                return Task.FromResult<AuthorizationPolicy?>(policy);
            }

            return _fallbackPolicyProvider.GetPolicyAsync(policyName);
        }

        public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
        {
            return _fallbackPolicyProvider.GetDefaultPolicyAsync();
        }

        public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
        {
            return _fallbackPolicyProvider.GetFallbackPolicyAsync();
        }
    }
}