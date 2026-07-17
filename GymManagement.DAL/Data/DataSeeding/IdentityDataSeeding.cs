using GymManagement.DAL.Data.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Data.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityDateAsync(RoleManager<IdentityRole> roleManager, 
            UserManager<ApplicationUser> userManager, 
            ILogger logger,
            CancellationToken ct = default)
        {
            bool hasUsers = await userManager.Users.AnyAsync(ct);
            bool hasRoles = await roleManager.Roles.AnyAsync(ct);
            if (hasUsers && hasRoles) return;

            var roles = new List<IdentityRole>()
            {
                new IdentityRole("SuperAdmin"),
                new IdentityRole("Admin")
            };

            foreach (var role in roles)
            {
                var exists = await roleManager.RoleExistsAsync(role.Name!);

                logger.LogInformation($"Role {role.Name} exists = {exists}");

                if (!exists)
                {
                    await roleManager.CreateAsync(role);
                }
            }
            foreach (var role in roles)
            {
                if(!await roleManager.RoleExistsAsync(role.Name!))
                {
                    var roleResult= await roleManager.CreateAsync(role);
                    if(!roleResult.Succeeded)
                    {
                        logger.LogError($"Failed to create role: {role.Name} : {string.Join(" ; ", roleResult.Errors.Select(e => e.Description))}");
                    }
                }
            }

            if(!hasUsers)
            {
                var MainAdmin = new ApplicationUser()
                {
                    UserName = "MainAdmin",
                    FirstName = "Main",
                    LastName = "Admin",
                    Email = "test@test.com",
                    PhoneNumber = "1234567890",

                };

                try
                {
                    //await userManager.CreateAsync(MainAdmin, "P@ssw0rd");
                    //await userManager.AddToRoleAsync(MainAdmin, "SuperAdmin");
                    #region Test
                    var result = await userManager.CreateAsync(MainAdmin, "P@ssw0rd");

                    if (!result.Succeeded)
                    {
                        logger.LogError(string.Join(" ; ", result.Errors.Select(e => e.Description)));
                        return;
                    }

                    var roleResult = await userManager.AddToRoleAsync(MainAdmin, "SuperAdmin");

                    if (!roleResult.Succeeded)
                    {
                        logger.LogError(string.Join(" ; ", roleResult.Errors.Select(e => e.Description)));
                    }
                    #endregion


                    var Admin = new ApplicationUser()
                    {
                        UserName = "Admin",
                        FirstName = "Admin",
                        LastName = "",
                        Email = "test01@test.com",
                        PhoneNumber = "1234567891",
                    };

                    await userManager.CreateAsync(Admin, "P@ssw0rd");
                    await userManager.AddToRoleAsync(Admin, "Admin");

                    logger.LogInformation("Identity Data Seeded");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Identity seeding failed");
                    return;

                }

            }

        }
    }
}
