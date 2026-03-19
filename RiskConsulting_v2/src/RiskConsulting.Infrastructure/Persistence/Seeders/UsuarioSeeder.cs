using RiskConsulting.Domain.Entities.Usuarios;
using RiskConsulting.Domain.Enums;

namespace RiskConsulting.Infrastructure.Persistence.Seeders;

public static class UsuarioSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (context.Usuarios.Any())
            return;

        var usuarios = new List<(string Nombre, string User, string Email, RolEnum Rol, string Password)>
        {
            ("Administrador",          "admin",       "admin@riskconsulting.com",       RolEnum.Administrador,         "Admin123!"),
            ("Juan Pérez",             "jperez",      "jperez@riskconsulting.com",       RolEnum.VerificadorDM,         "VerifDM123!"),
            ("María González",         "mgonzalez",   "mgonzalez@riskconsulting.com",    RolEnum.VerificadorDM,         "VerifDM123!"),
            ("Carlos Ramírez",         "cramirez",    "cramirez@riskconsulting.com",     RolEnum.VerificadorCompliance, "Compliance123!"),
            ("Ana Torres",             "atorres",     "atorres@riskconsulting.com",      RolEnum.VerificadorCompliance, "Compliance123!"),
            ("Cliente Demo",           "cliente",     "cliente@riskconsulting.com",      RolEnum.UsuarioExterno,        "Cliente123!"),
        };

        var entidades = usuarios.Select(u => new Usuario
        {
            NombreCompleto = u.Nombre,
            Usuario1       = u.User,
            Email          = u.Email,
            PasswordHash   = BCrypt.Net.BCrypt.HashPassword(u.Password, workFactor: 12),
            IdRol          = (int)u.Rol,
            Activo         = true,
            FechaCreacion  = DateTime.UtcNow,
        });

        context.Usuarios.AddRange(entidades);
        await context.SaveChangesAsync();
    }
}
