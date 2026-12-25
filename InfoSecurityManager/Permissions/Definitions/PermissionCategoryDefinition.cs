namespace InfoSecurityManager.Permissions.Definitions
{
    public class PermissionCategoryDefinition
    {
        public string Code { get; }

        public string Name { get; }

        public string? Description { get; }

        public int SortOrder { get; }

        public PermissionCategoryDefinition(string code, string name, string? description, int sortOrder)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("Код категорії не може бути порожнім.", nameof(code));
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Назва категорії не може бути порожньою.", nameof(name));
            }

            if (sortOrder < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(sortOrder), "Порядок сортування не може бути від'ємним.");
            }

            Code = code.Trim();
            Name = name.Trim();
            Description = description?.Trim();
            SortOrder = sortOrder;
        }
    }
}