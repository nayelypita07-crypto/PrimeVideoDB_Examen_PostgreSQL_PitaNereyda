using Microsoft.AspNetCore.Identity;

namespace PrimeVideoApp.Data;

public static class SeedData
{
    public static async Task InicializarAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Crear roles
        string[] roles = { "Administrador", "Consulta" };
        foreach (var rol in roles)
        {
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole(rol));
        }

        // Usuario Administrador por defecto
        var adminEmail = "admin@primevideo.com";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(adminUser, "Admin@123!");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(adminUser, "Administrador");
        }

        // Usuario Consulta por defecto
        var consultaEmail = "consulta@primevideo.com";
        if (await userManager.FindByEmailAsync(consultaEmail) == null)
        {
            var consultaUser = new ApplicationUser
            {
                UserName = consultaEmail,
                Email = consultaEmail,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(consultaUser, "Consulta@123!");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(consultaUser, "Consulta");
        }
    }
}
