namespace InfoSecurityManager.ViewModels
{
    public class RolePermissionsViewModel
    {
        public string RoleId { get; set; } = string.Empty;

        public string RoleName { get; set; } = string.Empty;

        public List<PermissionCategoryGroupViewModel> Categories { get; set; } = new();

        public List<string> SelectedPermissionCodes { get; set; } = new();
    }

    public class PermissionCategoryGroupViewModel
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public List<RolePermissionItemViewModel> Permissions { get; set; } = new();
    }

    public class RolePermissionItemViewModel
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsSelected { get; set; }
    }
}