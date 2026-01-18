using Microsoft.AspNetCore.Identity;
using Athlete.Web.Data;
using Microsoft.EntityFrameworkCore;
namespace Athlete.Web
    
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddDefaultIdentity<IdentityUser>(options => 
                { options.SignIn.RequireConfirmedAccount = false; }).AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddRazorPages();



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(name: "default", pattern: "{controller=Equipment}/{action=Index}/{id?}");
            app.MapRazorPages();
            using (var scope = app.Services.CreateScope()) 
            { 
                var services = scope.ServiceProvider;
                RoleSeeder.SeedRolesAndAdminAsync(services).Wait();
            }
            app.Run();
        }
    }
}
