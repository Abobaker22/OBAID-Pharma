using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.EntityFrameworkCore;
using OBAID_Pharma.Core.Interfaces;
using OBAID_Pharma.Infrastructure.Data;
using OBAID_Pharma.Infrastructure.Repositories;

namespace OBAID_Pharma
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // MVC + Localization
            builder.Services
                .AddControllersWithViews(options =>
                {
                    var adminPolicy = new AuthorizationPolicyBuilder()
                        .RequireAuthenticatedUser()
                        .Build();

                    options.Conventions.Add(
                        new AuthorizeAreaFolderConvention(
                            "Admin",
                            adminPolicy,
                            "/Admin/Account/Login"));
                })
                .AddViewLocalization()
                .AddDataAnnotationsLocalization();

            // Authentication
            builder.Services
                .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Admin/Account/Login";
                    options.LogoutPath = "/Admin/Account/Logout";
                    options.ExpireTimeSpan = TimeSpan.FromHours(8);
                    options.SlidingExpiration = true;
                });

            // Authorization
            builder.Services.AddAuthorization();

            // Localization
            var supportedCultures = new[] { "en", "ar" };

            builder.Services.Configure<RequestLocalizationOptions>(options =>
            {
                options
                    .SetDefaultCulture("en")
                    .AddSupportedCultures(supportedCultures)
                    .AddSupportedUICultures(supportedCultures);
            });

            // Session
            builder.Services.AddDistributedMemoryCache();

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Database
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            // Repositories
            builder.Services.AddScoped<IProductRepository, ProductRepository>();

            var app = builder.Build();

            // Localization
            app.UseRequestLocalization();

            // Error handling
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            // HTTPS
            app.UseHttpsRedirection();

            // Routing
            app.UseRouting();

            // Session
            app.UseSession();

            // Authentication & Authorization
            app.UseAuthentication();
            app.UseAuthorization();

            // Static assets
            app.MapStaticAssets();

            // Areas
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
                .WithStaticAssets();

            // Default route
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }

    /// <summary>
    /// Applies authorization to all controllers inside the specified Area.
    /// </summary>
    public class AuthorizeAreaFolderConvention : IControllerModelConvention
    {
        private readonly string _areaName;
        private readonly AuthorizationPolicy _policy;

        public AuthorizeAreaFolderConvention(
            string areaName,
            AuthorizationPolicy policy,
            string loginPath)
        {
            _areaName = areaName;
            _policy = policy;
        }

        public void Apply(ControllerModel controller)
        {
            if (!controller.RouteValues.TryGetValue("area", out var area))
            {
                return;
            }

            if (!string.Equals(
                    area?.ToString(),
                    _areaName,
                    StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            controller.Filters.Add(new AuthorizeFilter(_policy));
        }
    }
}