using InfoSecurityManager.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace InfoSecurityManager.Data
{
    public class ApplicationDbContext : IdentityDbContext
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
