//using PackMan.Repositories;

using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PackMan.Data;
using PackMan.Models;
using Microsoft.AspNetCore.Identity;
using PackMan.Repositories;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
  options.Filters.Add(new AuthorizeFilter());
});
builder.Services.AddDbContext<PackManDbContext>(options =>
  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
  options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
  options.Lockout.MaxFailedAccessAttempts = 5;
  options.Lockout.AllowedForNewUsers = true;
  options.Password.RequiredLength = 8;
  options.Password.RequireNonAlphanumeric = false;
})

.AddEntityFrameworkStores<PackManDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
  options.LoginPath = "/Login/Login";
  options.AccessDeniedPath = "/Login/Login";
});

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IPalletRepository, PalletRepository>();
builder.Services.AddScoped<IElementRepository, ElementRepository>();
builder.Services.AddScoped<ISettingsRepository, SettingsRepository>();

var app = builder.Build();

//DETTE ER EN TEST PERSON.
if (app.Environment.IsDevelopment()) {
  using var scope = app.Services.CreateScope();
  var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

  if (await userManager.FindByEmailAsync("admin@admin.dk") == null) {
    var testUser = new AppUser {
      UserName = "admin@admin.dk",
      Email = "admin@admin.dk"
    };
    await userManager.CreateAsync(testUser, "Admin123");
  }
}
//DETTE ER EN TEST PERSON.

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Login}/{id?}")
  .WithStaticAssets();


  app.Run();
