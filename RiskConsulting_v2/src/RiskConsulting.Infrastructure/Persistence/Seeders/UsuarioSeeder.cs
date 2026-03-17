using RiskConsulting.Domain.Entities.Usuarios;
using RiskConsulting.Domain.Enums;

namespace RiskConsulting.Infrastructure.Persistence.Seeders;

public static class UsuarioSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (context.Usuarios.Any())
            return;

        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!", workFactor: 12);

        var admin = new Usuario
        {
            NombreCompleto = "Administrador",
            Usuario1       = "admin",
            Email          = "admin@riskconsulting.com",
            PasswordHash   = passwordHash,
            IdRol          = (int)RolEnum.Administrador,
            Activo         = true,
            FechaCreacion  = DateTime.UtcNow
        };

        context.Usuarios.Add(admin);
        await context.SaveChangesAsync();
    }
}
