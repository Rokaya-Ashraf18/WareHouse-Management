using LogicStock.BLL.Mapping.Mapper;
using LogicStock.BLL.Services;
using LogicStock.BLL.Services.Abstraction;
using LogicStock.BLL.Services.Implementation;
using LogicStock.BLL.Services.Interfaces;
using LogicStock.DAL.Context;
using LogicStock.DAL.Entities;
using LogicStock.DAL.Repositories.Abstraction;
using LogicStock.DAL.Repositories.Implementation;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Presentation
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddDbContext<AppDbContext>(options =>
          options.UseSqlServer(
          builder.Configuration.GetConnectionString("DefaultConnection")
           ));
          
            builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

            //Identity config

            builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
            {
                // Password Configuration
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;

                // User Configuration
                options.User.RequireUniqueEmail = true;

                // SignIn Configuration
                options.SignIn.RequireConfirmedAccount = false;

                // Lockout Configuration
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(15);
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";

                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true;

                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
            });

            builder.Services.AddAuthorization(options =>
            {
                options.FallbackPolicy =
                    new AuthorizationPolicyBuilder()
                        .RequireAuthenticatedUser()
                        .Build();
            });
            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add(
                    new AutoValidateAntiforgeryTokenAttribute());
            });
            // Add services to the container.
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<IStockLevelRepo, StockLevelRepo>();
            builder.Services.AddScoped<IInBoundSrvice, InBoundService>();
            builder.Services.AddScoped<IOutBoundService, OutBoundService>();
            builder.Services.AddScoped<ITransferService, TransferService>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IWarehouseService, WarehouseService>();
            builder.Services.AddScoped<ISupplierService, SupplierService>();
            builder.Services.AddScoped<IReportsService, ReportsService>();
            builder.Services.AddScoped<IRoleService, RoleService>();
            builder.Services.AddScoped<QRCodeService>();
            builder.Services.AddControllersWithViews();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            using (var scope = app.Services.CreateScope())
            {
                await IdentitySeeder.SeedAsync(
                    scope.ServiceProvider);
            }
            app.Run();
        }
    }
}
