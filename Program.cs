using Microsoft.EntityFrameworkCore;
using MedicalSupplies.Mvc.Data;
using MedicalSupplies.Mvc.Options;
using MedicalSupplies.Mvc.Repositories;
using MedicalSupplies.Mvc.Services;
using MedicalSupplies.Mvc.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using System.Text.Json;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ================================
// Serilog
// ================================
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// ================================
// MVC
// ================================
builder.Services.AddControllersWithViews();

builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection("AppSettings"));

// ================================
// Database
// ================================
builder.Services.AddDbContext<MedicalSupplyDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ================================
// Identity
// ================================
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;

        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<MedicalSupplyDbContext>()
    .AddDefaultTokenProviders();

// ================================
// Authorization Policies (Lab06)
// ================================
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanViewSupply",
        policy => policy.RequireRole("Admin", "Staff"));

    options.AddPolicy("CanManageSupply",
        policy => policy.RequireRole("Admin"));

    options.AddPolicy("CanIssueSupply",
        policy => policy.RequireRole("Admin", "Staff"));

    options.AddPolicy("CanViewAuditLog",
        policy => policy.RequireRole("Admin"));

    options.AddPolicy("CanUploadSupplyImage",
        policy => policy.RequireRole("Admin"));
});

// ================================
// Cookie
// ================================
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";

    options.Cookie.HttpOnly = true;

    options.SlidingExpiration = true;

    options.ExpireTimeSpan = TimeSpan.FromHours(8);
});

// ================================
// Dependency Injection
// ================================
builder.Services.AddScoped<ISupplyRepository, SupplyRepository>();
builder.Services.AddScoped<IIssueRepository, IssueRepository>();
builder.Services.AddScoped<ISupplyService, SupplyService>();
builder.Services.AddScoped<IIssueService, IssueService>();
builder.Services.AddScoped<IFileUploadService, FileUploadService>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();

// ================================
// Problem Details
// ================================
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] =
            context.HttpContext.TraceIdentifier;

        context.ProblemDetails.Extensions["timestamp"] =
            DateTime.UtcNow;

        context.ProblemDetails.Extensions["path"] =
            context.HttpContext.Request.Path;
    };
});
// ================================
// Health Checks
// ================================
builder.Services.AddHealthChecks()
    .AddCheck("self",
        () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy())
    .AddDbContextCheck<MedicalSupplyDbContext>("database");

var app = builder.Build();

// ================================
// Seed Identity
// ================================
using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(scope.ServiceProvider);
}

// ================================
// Middleware
// ================================
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

// ================================
// Health Endpoint
// ================================
app.MapHealthChecks("/health/live",
    new HealthCheckOptions
    {
        Predicate = _ => false
    });

app.MapHealthChecks("/health/ready",
    new HealthCheckOptions
    {
        ResponseWriter = async (context, report) =>
        {
            context.Response.ContentType = "application/json";

            var response = new
            {
                status = report.Status.ToString(),
                checks = report.Entries.Select(e => new
                {
                    name = e.Key,
                    status = e.Value.Status.ToString()
                })
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    });

// ================================
// Routing
// ================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();