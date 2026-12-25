namespace InfoSecurityManager.Permissions.Definitions
{
    public class PermissionDefinition
    {
        public string Code { get; }

        public string Name { get; }

        public string? Description { get; }

        public string CategoryCode { get; }

        public PermissionDefinition(string code, string name, string? description, string categoryCode)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("Код дозволу не може бути порожнім.", nameof(code));
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Назва дозволу не може бути порожньою.", nameof(name));
            }

            if (string.IsNullOrWhiteSpace(categoryCode))
            {
                throw new ArgumentException("Код категорії не може бути порожнім.", nameof(categoryCode));
            }

            Code = code.Trim();
            Name = name.Trim();
            Description = description?.Trim();
            CategoryCode = categoryCode.Trim();
        }
    }
}