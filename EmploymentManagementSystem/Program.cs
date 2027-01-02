using EmploymentManagement.BLL.Services;
using EmploymentManagement.Data;
using EmploymentManagement.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EmploymentManagementSystem.Seed;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
// AddScoped veut dire qu'une nouvelle instance du service est créée pour chaque requête HTTP, et partagée pendant cette requête.
// C'est la durée de vie qui convient aux services qui utilisent un DbContext
builder.Services.AddScoped<EmployeService>();
builder.Services.AddScoped<DepartementService>();
builder.Services.AddScoped<CongeService>();
builder.Services.AddScoped<PaieService>();
builder.Services.AddScoped<AbsenceService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<PointageService>();
builder.Services.AddScoped<EquipeService>();
builder.Services.AddScoped<FormationService>();
builder.Services.AddScoped<AuditService>();

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();   // on accepte le proxy de Railway
    options.KnownProxies.Clear();
});
var app = builder.Build();

app.UseForwardedHeaders();



using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync(); // crée ou met à jour les tables

    await IdentitySeeder.SeedAsync(scope.ServiceProvider); //puis rôles et admin
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");



app.Run();

