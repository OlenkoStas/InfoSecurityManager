
namespace InfoSecurityManager.Permissions.Definitions
{
    public static class PermissionPolicy
    {
        public const string Prefix = "Permission:";
        public const string Claim = "Permission";

        public static string For<TPermission>(TPermission permission) where TPermission : Enum
        {
            return Prefix + permission.ToString();
        }
    }
}