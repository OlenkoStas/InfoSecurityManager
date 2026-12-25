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
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<PermissionCategory> PermissionCategories { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SecurityMeasure>()
                .Property(m => m.Status)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            modelBuilder.Entity<Incident>()
                .Property(i => i.Status)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            modelBuilder.Entity<Incident>()
                .Property(i => i.IncidentType)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            modelBuilder.Entity<Incident>()
                .Property(i => i.Severity)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            modelBuilder.Entity<Asset>()
                .Property(i => i.Status)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            modelBuilder.Entity<Asset>()
                .Property(a => a.ConfidentialityLevel)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            modelBuilder.Entity<PermissionCategory>(entity =>
            {
                entity.HasIndex(c => c.Code)
                    .IsUnique();

                entity.Property(c => c.Code)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(c => c.Description)
                    .HasMaxLength(500);
            });

            modelBuilder.Entity<Permission>(entity =>
            {
                entity.HasIndex(p => p.Code)
                    .IsUnique();

                entity.Property(p => p.Code)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(p => p.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(p => p.Description)
                    .HasMaxLength(500);

                entity.HasOne(p => p.Category)
                    .WithMany(c => c.Permissions)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
