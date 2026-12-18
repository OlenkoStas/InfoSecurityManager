using InfoSecurityManager.Data;
using InfoSecurityManager.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using InfoSecurityManager.Models;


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


var app = builder.Build();

//create roles
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Administrator", "User" }; //TODO

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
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
