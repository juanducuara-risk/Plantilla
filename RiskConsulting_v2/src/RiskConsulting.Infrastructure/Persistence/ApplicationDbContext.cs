using Microsoft.EntityFrameworkCore;
using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Entities.Scoring;
using RiskConsulting.Domain.Entities.Usuarios;

namespace RiskConsulting.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<FormularioDatosBasicos> FormulariosDatosBasicos => Set<FormularioDatosBasicos>();
    public DbSet<PersonaNatural> PersonasNaturales => Set<PersonaNatural>();
    public DbSet<PersonaJuridica> PersonasJuridicas => Set<PersonaJuridica>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<UsuarioExterno> UsuariosExternos => Set<UsuarioExterno>();
    public DbSet<RefreshToken>  RefreshTokens  => Set<RefreshToken>();
    public DbSet<ScoringRiesgo> ScoringRiesgos => Set<ScoringRiesgo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
