using InfoSecurityManager.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace InfoSecurityManager.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Asset> Assets { get; set; }

        public DbSet<Incident> Incidents { get; set; }

        public DbSet<SecurityMeasure> SecurityMeasures { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }
    }
}
