namespace InfoSecurityManager.Permissions.Definitions
{
    public class PermissionCategoryDefinition
    {
        public string Code { get; }

        public string Name { get; }

        public string? Description { get; }

        public int SortOrder { get; }

        public PermissionCategoryDefinition(
            string code,
            string name,
            string? description,
            int sortOrder)
        {
            Code = code;
            Name = name;
            Description = description;
            SortOrder = sortOrder;
        }
    }
}