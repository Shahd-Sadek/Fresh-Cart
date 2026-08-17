using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using myshop.Models.Enums;
using myshop.Models.IdentityEntities;

namespace myshop.DAL.Data
{
	public static class IdentitySeeder
	{
		public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
		{
			var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
			string[] roles = Enum.GetNames<UserTypeEnum>();
			foreach (var role in roles)
			{
				bool roleExist = await roleManager.RoleExistsAsync(role);
				if (!roleExist)
					await roleManager.CreateAsync(new IdentityRole<Guid>(role));
			}

			await SeedAdminUserAsync(serviceProvider);
		}

		public static async Task SeedAdminUserAsync(IServiceProvider serviceProvider)
		{
			var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
			
			string adminEmail = "admin@myshop.com";
			var adminUser = await userManager.FindByEmailAsync(adminEmail);

			if (adminUser == null)
			{
				adminUser = new ApplicationUser
				{
					UserName = "admin",
					Email = adminEmail,
					FirstName = "System",
					LastName = "Admin",
					EmailConfirmed = true
				};

				var result = await userManager.CreateAsync(adminUser, "Admin123!");
				if (result.Succeeded)
				{
					await userManager.AddToRoleAsync(adminUser, UserTypeEnum.Admin.ToString());
				}
			}
		}
	}
}
