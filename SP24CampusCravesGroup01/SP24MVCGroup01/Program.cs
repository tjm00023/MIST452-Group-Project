using GoogleMaps.LocationServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SP24ClassGroup01;
using SP24MVCGroup01.Data;
using SP24MVCGroup01.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString,
    sqlOptionsBuilder => sqlOptionsBuilder.EnableRetryOnFailure()));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<AppUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();
builder.Services.AddTransient<IMaintenanceRepo, MaintenanceRepo>();
builder.Services.AddTransient<IBusinessRepo, BusinessRepo>();
builder.Services.AddTransient<IAddressRepo, AddressRepo>();

builder.Services.AddTransient<IMenuItemRepo, MenuItemRepo>();
builder.Services.AddTransient<IScheduleRepo, ScheduleRepo>();

builder.Services.AddTransient<IAppUserRepo, AppUserRepo>();
builder.Services.AddTransient<IEventRepo, EventRepo>();

// GoogleLocationService from User Secrets / env vars
builder.Services.AddSingleton<GoogleLocationService>(sp =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    var apiKey = cfg["GoogleApiKey"]
                 ?? throw new InvalidOperationException("GoogleApiKey not configured.");
    return new GoogleLocationService(apiKey);
});
builder.Services.Configure<AzureMapsOptions>(
    builder.Configuration.GetSection("AzureMaps"));

var app = builder.Build();

ServiceLocator.Init(app.Services);

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        InitialDatabase.InitializeDatabase(services);
    }
    catch (Exception serviceException)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(serviceException, "Error occured while populating database");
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
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
