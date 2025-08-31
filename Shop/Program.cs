using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;
using System.Threading.Tasks;

namespace Shop;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        builder.Services.AddDbContext<ShopDbContext>(options =>
            options.UseSqlServer(connectionString));
        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        builder.Services.AddDefaultIdentity<User>(options =>
        {
            options.SignIn.RequireConfirmedAccount = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
        })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ShopDbContext>();
        builder.Services.AddControllersWithViews();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseMigrationsEndPoint();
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

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Shop}/{action=Index}/{id?}");
        app.MapRazorPages();

        //await AddAdminAsync(app.Services);

        app.Run();
    }

    //public static  async Task AddAdminAsync(IServiceProvider services)
    //{
    //    using var scope = services.CreateScope();
    //    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    //    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

    //    var roles = new[] { "Admin", "Manager", "Customer" };
    //    foreach (var r in roles)
    //        if (!await roleManager.RoleExistsAsync(r))
    //            await roleManager.CreateAsync(new IdentityRole(r));

    //    const string adminEmail = "admin@shop.local";
    //    const string adminPass = "admin123!";

    //    var admin = await userManager.FindByEmailAsync(adminEmail);
    //    if (admin is null)
    //    {
    //        admin = new User
    //        {
    //            UserName = adminEmail,
    //            Email = adminEmail,
    //            EmailConfirmed = true, 
    //            Address = "none",
    //            FullName = "admin"
    //        };
    //        var createRes = await userManager.CreateAsync(admin, adminPass);
    //        if (!createRes.Succeeded)
    //        {
    //            var errors = string.Join("; ", createRes.Errors.Select(e => e.Description));
    //            throw new InvalidOperationException("Не удалось создать админа: " + errors);
    //        }
    //    }

    //    if (!await userManager.IsInRoleAsync(admin, "Admin"))
    //        await userManager.AddToRoleAsync(admin, "Admin");
    //}

}
