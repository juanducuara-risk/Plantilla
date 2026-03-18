using Microsoft.EntityFrameworkCore;
using RiskConsulting.Domain.Entities.Declaraciones;
using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Entities.Scoring;
using RiskConsulting.Domain.Entities.Usuarios;

namespace RiskConsulting.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    // Formularios
    public DbSet<FormularioDatosBasicos>    FormulariosDatosBasicos   => Set<FormularioDatosBasicos>();
    public DbSet<PersonaNatural>            PersonasNaturales         => Set<PersonaNatural>();
    public DbSet<PersonaJuridica>           PersonasJuridicas         => Set<PersonaJuridica>();
    public DbSet<InformacionFinanciera>     InformacionesFinancieras  => Set<InformacionFinanciera>();
    public DbSet<InformacionPep>            InformacionesPep          => Set<InformacionPep>();
    public DbSet<FamiliarPep>               FamiliaresPep             => Set<FamiliarPep>();
    public DbSet<Accionista>                Accionistas               => Set<Accionista>();
    public DbSet<BeneficiarioFinal>         BeneficiariosFinal        => Set<BeneficiarioFinal>();
    public DbSet<HistorialEstadoFormulario> HistorialEstados          => Set<HistorialEstadoFormulario>();

    // Declaraciones
    public DbSet<TipoDeclaracion>       TiposDeclaracion       => Set<TipoDeclaracion>();
    public DbSet<DeclaracionFormulario> DeclaracionesFormulario => Set<DeclaracionFormulario>();

    // Usuarios
    public DbSet<Usuario>        Usuarios        => Set<Usuario>();
    public DbSet<UsuarioExterno> UsuariosExternos => Set<UsuarioExterno>();
    public DbSet<RefreshToken>   RefreshTokens   => Set<RefreshToken>();

    // Scoring
    public DbSet<ScoringRiesgo> ScoringRiesgos => Set<ScoringRiesgo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
