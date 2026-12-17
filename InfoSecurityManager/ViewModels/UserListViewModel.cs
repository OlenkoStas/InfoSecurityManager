namespace InfoSecurityManager.ViewModels
{
    public class UserListViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? UserName { get; set; }

        public IList<string> Roles { get; set; } = new List<string>();

        public bool EmailConfirmed { get; set; }

        public bool IsLockedOut { get; set; }
    }
}
