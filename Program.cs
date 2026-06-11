using FinalExam.DAL;
using FinalExam.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddIdentity<AppUser, IdentityRole>(OptionsBuilderConfigurationExtensions =>
{
    OptionsBuilderConfigurationExtensions.Password.RequireDigit = true;
    OptionsBuilderConfigurationExtensions.Password.RequireLowercase = true;
    OptionsBuilderConfigurationExtensions.Password.RequireNonAlphanumeric = true;
    OptionsBuilderConfigurationExtensions.Password.RequireUppercase = true;
    OptionsBuilderConfigurationExtensions.Password.RequiredLength = 8;
    OptionsBuilderConfigurationExtensions.Password.RequiredUniqueChars = 1;
}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();





var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name:"default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.UseStaticFiles();
app.Run();
