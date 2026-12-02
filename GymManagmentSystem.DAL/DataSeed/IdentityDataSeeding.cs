using GymManagementSystem.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace GymManagementSystem.DAL.DataSeed
{
    public static class IdentityDataSeeding
    {
        private const string SeedPassword = "P@ssw0rd";

        public static async Task SeedAsync(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            ILogger logger,
            CancellationToken ct = default)
        {
            try
            {
                foreach (var roleName in new[] { "SuperAdmin", "Admin" })
                {
                    if (!await roleManager.RoleExistsAsync(roleName))
                    {
                        var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                        EnsureSucceeded(result, $"create role {roleName}", logger);
                    }
                }

                var superAdmin = await EnsureUserAsync(
                    userManager,
                    "maysoonahmed@gmail.com",
                    "maysoonahmed",
                    "Maysoon",
                    "Ahmed",
                    logger);
                await EnsureRoleAsync(userManager, superAdmin, "SuperAdmin", "Admin", logger);

                var admin = await EnsureUserAsync(
                    userManager,
                    "marwaibrahim@gmail.com",
                    "marwaibrahim",
                    "Marwa",
                    "Ibrahim",
                    logger);
                await EnsureRoleAsync(userManager, admin, "Admin", "SuperAdmin", logger);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Identity seeding failed.");
                throw;
            }
        }

        private static async Task<ApplicationUser> EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string userName,
            string firstName,
            string lastName,
            ILogger logger)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is not null)
                return user;

            user = new ApplicationUser
            {
                FirstName = firstName,
                LastName = lastName,
                UserName = userName,
                Email = email
            };

            EnsureSucceeded(await userManager.CreateAsync(user, SeedPassword), $"create seed user {email}", logger);
            logger.LogInformation("Seeded account {Email}.", email);
            return user;
        }

        private static async Task EnsureRoleAsync(
            UserManager<ApplicationUser> userManager,
            ApplicationUser user,
            string roleToKeep,
            string roleToRemove,
            ILogger logger)
        {
            if (await userManager.IsInRoleAsync(user, roleToRemove))
                EnsureSucceeded(await userManager.RemoveFromRoleAsync(user, roleToRemove), $"remove {roleToRemove} role", logger);

            if (!await userManager.IsInRoleAsync(user, roleToKeep))
                EnsureSucceeded(await userManager.AddToRoleAsync(user, roleToKeep), $"assign {roleToKeep} role", logger);
        }

        private static void EnsureSucceeded(IdentityResult result, string operation, ILogger logger)
        {
            if (result.Succeeded)
                return;

            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            logger.LogError("Failed to {Operation}: {Errors}", operation, errors);
            throw new InvalidOperationException($"Failed to {operation}: {errors}");
        }
    }
}
