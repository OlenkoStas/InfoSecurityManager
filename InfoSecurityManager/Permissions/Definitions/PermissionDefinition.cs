namespace InfoSecurityManager.Permissions.Definitions
{
    public class PermissionDefinition
    {
        public string Code { get; }

        public string Name { get; }

        public string? Description { get; }

        public string CategoryCode { get; }

        public PermissionDefinition(
            string code,
            string name,
            string? description,
            string categoryCode)
        {
            Code = code;
            Name = name;
            Description = description;
            CategoryCode = categoryCode;
        }
    }
}