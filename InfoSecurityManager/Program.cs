using InfoSecurityManager.Constants.Enums;
using InfoSecurityManager.Data;
using InfoSecurityManager.Models;
using InfoSecurityManager.Permissions.Authorization;
using InfoSecurityManager.Permissions.Definitions;
using InfoSecurityManager.Permissions.Initialization;
using InfoSecurityManager.Permissions.Modules.Assets;
using InfoSecurityManager.Permissions.Modules.AuditLogs;
using InfoSecurityManager.Permissions.Modules.Incidents;
using InfoSecurityManager.Permissions.Modules.SecurityMeasures;
using InfoSecurityManager.Permissions.Modules.Users;
using InfoSecurityManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();


SecuritySettings securitySettings = builder.Configuration.GetSection("SecuritySettings").Get<SecuritySettings>() ?? new SecuritySettings();
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    // Політика паролів
    options.Password.RequiredLength = securitySettings.Password.RequiredLength;
    options.Password.RequireDigit = securitySettings.Password.RequireDigit;
    options.Password.RequireLowercase = securitySettings.Password.RequireLowercase;
    options.Password.RequireUppercase = securitySettings.Password.RequireUppercase;
    options.Password.RequireNonAlphanumeric = securitySettings.Password.RequireNonAlphanumeric;

    // Блокування облікових записів
    options.Lockout.AllowedForNewUsers = securitySettings.Lockout.AllowedForNewUsers;
    options.Lockout.MaxFailedAccessAttempts = securitySettings.Lockout.MaxFailedAccessAttempts;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(securitySettings.Lockout.DefaultLockoutTimeSpanMinutes);
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();


builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AuditIntegrityService>();
builder.Services.AddScoped<AuditHashService>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<PermissionCategoryService>();
builder.Services.AddScoped<PermissionService>();
builder.Services.AddScoped<RolePermissionService>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddScoped<PermissionDefinitionSyncService>();
builder.Services.AddScoped<SystemRolePermissionInitializer>();

builder.Services.AddSingleton<IPermissionDefinitionProvider, UserPermissionDefinitionProvider>();
builder.Services.AddSingleton<IPermissionDefinitionProvider, AssetPermissionDefinitionProvider>();
builder.Services.AddSingleton<IPermissionDefinitionProvider, IncidentPermissionDefinitionProvider>();
builder.Services.AddSingleton<IPermissionDefinitionProvider, SecurityMeasurePermissionDefinitionProvider>();
builder.Services.AddSingleton<IPermissionDefinitionProvider, AuditLogPermissionDefinitionProvider>();

builder.Services.AddSingleton<PermissionDefinitionRegistry>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();


var app = builder.Build();

// Initialize database, roles and permissions
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var context = services.GetRequiredService<ApplicationDbContext>();

    // Create database if it does not exist
    await context.Database.EnsureCreatedAsync();


    // Create system and default roles if they do not exist
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    var rolesToCreate = Enum.GetNames<SystemRoles>().Concat(Enum.GetNames<DefaultRoles>());

    foreach (var role in rolesToCreate)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var result = await roleManager.CreateAsync(new IdentityRole(role));

            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Не вдалося створити роль {role}: " + string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }

    // Synchronize permission definitions
    var permissionSyncService = services.GetRequiredService<PermissionDefinitionSyncService>();
    await permissionSyncService.SyncAsync();

    // system role permission initializer
    var rolePermissionInitializer = services.GetRequiredService<SystemRolePermissionInitializer>();
    await rolePermissionInitializer.InitializeAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Custom HTTP status pages (404, 403, etc.)
app.UseStatusCodePagesWithReExecute("/Error/{0}");

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
