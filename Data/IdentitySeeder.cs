using MedicalSupplies.Mvc.Models;
using Microsoft.AspNetCore.Identity;

namespace MedicalSupplies.Mvc.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager =
            services.GetRequiredService<RoleManager<IdentityRole>>();

        var userManager =
            services.GetRequiredService<UserManager<ApplicationUser>>();

        // =====================================
        // Seed Roles
        // =====================================

        string[] roles =
        {
            "Admin",
            "Staff",
            "User"
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult =
                    await roleManager.CreateAsync(
                        new IdentityRole(role));

                if (!roleResult.Succeeded)
                {
                    throw new Exception(
                        $"Không thể tạo Role: {role}");
                }
            }
        }

        // =====================================
        // Seed Admin
        // =====================================

        await CreateUserIfNotExists(
            userManager,
            fullName: "System Administrator",
            email: "admin@medical.local",
            password: "Admin123!",
            role: "Admin");

        // =====================================
        // Seed Staff
        // =====================================

        await CreateUserIfNotExists(
            userManager,
            fullName: "Medical Staff",
            email: "staff@medical.local",
            password: "Staff123!",
            role: "Staff");

        // =====================================
        // Seed User
        // =====================================

        await CreateUserIfNotExists(
            userManager,
            fullName: "Normal User",
            email: "user@medical.local",
            password: "User123!",
            role: "User");
    }

    private static async Task CreateUserIfNotExists(
        UserManager<ApplicationUser> userManager,
        string fullName,
        string email,
        string password,
        string role)
    {
        var user =
            await userManager.FindByEmailAsync(email);

        if (user != null)
        {
            // Nếu user đã tồn tại nhưng chưa có role
            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }

            return;
        }

        user = new ApplicationUser
        {
            FullName = fullName,
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var createResult =
            await userManager.CreateAsync(user, password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(
                Environment.NewLine,
                createResult.Errors.Select(
                    e => $"{e.Code}: {e.Description}"));

            throw new Exception(errors);
        }

        var roleResult =
            await userManager.AddToRoleAsync(user, role);

        if (!roleResult.Succeeded)
        {
            var errors = string.Join(
                Environment.NewLine,
                roleResult.Errors.Select(
                    e => $"{e.Code}: {e.Description}"));

            throw new Exception(errors);
        }
    }
}