using Microsoft.EntityFrameworkCore;
using ProyectoEcoCycle.Components.Data;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Services;

public static class AdminSeedService
{
    public static async Task CrearAdministradorInicialAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<EcocycleDBContext>>();
        var passwordService = scope.ServiceProvider.GetRequiredService<PasswordService>();

        var nombre = configuration["DefaultAdmin:Nombre"] ?? "Administrador EcoCycle";
        var correo = (configuration["DefaultAdmin:Correo"] ?? "admin@ecocycle.com").Trim().ToLower();
        var contrasena = configuration["DefaultAdmin:Contrasena"] ?? "Admin12345";

        try
        {
            await using var db = await factory.CreateDbContextAsync();
            await db.Database.MigrateAsync();

            var adminExistente = await db.Usuarios
                .FirstOrDefaultAsync(u => u.Correo.ToLower() == correo);

            if (adminExistente is null)
            {
                await db.Usuarios.AddAsync(new Usuario
                {
                    Nombre = nombre,
                    Correo = correo,
                    Contrasena = passwordService.HashPassword(contrasena),
                    Puntos = 1000,
                    Rol = UsuarioRoles.Administrador
                });

                await db.SaveChangesAsync();
                return;
            }

            if (UsuarioRoles.Normalizar(adminExistente.Rol) != UsuarioRoles.Administrador)
            {
                adminExistente.Rol = UsuarioRoles.Administrador;
                await db.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"No se pudo crear el administrador inicial: {ex.Message}");
        }
    }
}
