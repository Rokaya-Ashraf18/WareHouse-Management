using LogicStock.BLL.Mapping.Mapper;
using LogicStock.BLL.Services;
using LogicStock.BLL.Services.Abstraction;
using LogicStock.BLL.Services.Implementation;
using LogicStock.BLL.Services.Interfaces;
using LogicStock.DAL.Context;
using LogicStock.DAL.Repositories.Abstraction;
using LogicStock.DAL.Repositories.Implementation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace Presentation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddDbContext<AppDbContext>(options =>
          options.UseSqlServer(
          builder.Configuration.GetConnectionString("DefaultConnection")
           ));
            builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

            //Identity config
            builder.Services.AddIdentity<IdentityUser, IdentityRole>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();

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

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
