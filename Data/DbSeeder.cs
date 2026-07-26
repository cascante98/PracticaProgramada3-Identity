using Microsoft.AspNetCore.Identity;

namespace ClaseEF.Data;

// Crea los roles y el usuario administrador al arrancar la aplicacion,
// solo si todavia no existen. Asi el admin queda "creado desde la base"
// y no por el formulario de registro.
public static class DbSeeder
{
    public const string RolAdministrador = "Administrador";
    public const string RolCliente = "Cliente";

    // Credenciales del unico administrador.
    private const string AdminEmail = "admin@clinica.com";
    private const string AdminPassword = "Admin123$";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        // 1) Crear los dos roles si no existen.
        foreach (var rol in new[] { RolAdministrador, RolCliente })
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }

        // 2) Crear el usuario administrador si no existe.
        var admin = await userManager.FindByEmailAsync(AdminEmail);
        if (admin is null)
        {
            admin = new IdentityUser
            {
                UserName = AdminEmail,
                Email = AdminEmail,
                EmailConfirmed = true
            };

            var resultado = await userManager.CreateAsync(admin, AdminPassword);
            if (resultado.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, RolAdministrador);
            }
        }
    }
}
