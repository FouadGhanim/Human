using Human.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace Human
{
    public static class SeedData
    {
        public static async Task EnsureSeedDataAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string adminRole = "Admin";
            if (!await roleMgr.RoleExistsAsync(adminRole))
                await roleMgr.CreateAsync(new IdentityRole(adminRole));

            // بيانات الأدمن الإفتراضية — غيّرها
            var adminEmail = "admin@ensan.local";
            var adminPassword = "P@ssw0rd123"; 
            var adminName = "Admin";

            var existing = await userMgr.FindByEmailAsync(adminEmail);
            if (existing == null)
            {
                var user = new ApplicationUser
                {
                    UserName = adminName,
                    Email = adminEmail,
                    EmailConfirmed = true,
                  
                    PhoneNumber = null
                };

                var create = await userMgr.CreateAsync(user, adminPassword);
                if (create.Succeeded)
                {
                    await userMgr.AddToRoleAsync(user, adminRole);
                }
                else
                {
                    // لو حابب تسجل الأخطاء: console أو logger
                }
            }
            else
            {
                // تأكد أن للمستخدم دور الأدمن
                var roles = await userMgr.GetRolesAsync(existing);
                if (!roles.Contains(adminRole))
                    await userMgr.AddToRoleAsync(existing, adminRole);
            }
        }
    }
}
