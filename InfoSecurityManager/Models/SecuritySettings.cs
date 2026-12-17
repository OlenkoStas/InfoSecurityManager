
namespace InfoSecurityManager.Models
{
    public class SecuritySettings
    {
        public PasswordSettings Password { get; set; } = new();

        public LockoutSettings Lockout { get; set; } = new();
    }

    public class PasswordSettings
    {
        public int RequiredLength { get; set; }

        public bool RequireDigit { get; set; }

        public bool RequireLowercase { get; set; }

        public bool RequireUppercase { get; set; }

        public bool RequireNonAlphanumeric { get; set; }
    }

    public class LockoutSettings
    {
        public bool AllowedForNewUsers { get; set; }

        public int MaxFailedAccessAttempts { get; set; }

        public int DefaultLockoutTimeSpanMinutes { get; set; }
    }
}
