
using LogicStock.BLL.Constants;
using LogicStock.DAL.Entities;
using LogicStock.DAL.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LogicStock.BLL.Services.Implementation
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            IServiceProvider services)
        {
            var roleManager = services
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = services
                .GetRequiredService<UserManager<AppUser>>();

            var configuration = services
                .GetRequiredService<IConfiguration>();

            var context = services
                .GetRequiredService<AppDbContext>();

            // Create Roles
            foreach (var role in Roles.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    EnsureSuccess(result);
                }
            }

            // Read Admin Credentials
            var adminEmail = configuration["Admin:Email"];
            var adminPassword = configuration["Admin:Password"];

            if (string.IsNullOrWhiteSpace(adminEmail) ||
                string.IsNullOrWhiteSpace(adminPassword))
            {
                return;
            }

            // Check Existing Admin
            var existingAdmin =
                await userManager.FindByEmailAsync(adminEmail);

            if (existingAdmin != null)
            {
                if (!await userManager.IsInRoleAsync(
                    existingAdmin, Roles.Admin))
                {
                    throw new InvalidOperationException(
                        "Admin email belongs to a non-admin account.");
                }

                return;
            }

            await using var transaction =
                await context.Database.BeginTransactionAsync();

            // Create Admin Account
            var admin = new AppUser
            {
                FullName = "System Administrator",
                UserName = "admin",
                Email = adminEmail,
                WarehouseId = null,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await userManager.CreateAsync(
                admin, adminPassword);

            EnsureSuccess(createResult);

            // Assign Admin Role
            var roleResult = await userManager.AddToRoleAsync(
                admin, Roles.Admin);

            EnsureSuccess(roleResult);

            await transaction.CommitAsync();
        }

        private static void EnsureSuccess(IdentityResult result)
        {
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        result.Errors.Select(e => e.Description)));
            }
        }
    }
}
