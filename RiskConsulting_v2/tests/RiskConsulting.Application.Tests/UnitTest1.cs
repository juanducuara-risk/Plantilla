// Tests de unidad para los handlers principales del sistema KYC.
// Convencion: Metodo_Escenario_ResultadoEsperado

using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RiskConsulting.Application.Auth.Commands.Login;
using RiskConsulting.Application.Common.Interfaces;
using RiskConsulting.Application.Formularios.Commands.CrearFormulario;
using RiskConsulting.Application.Scoring.Commands.CalcularScoring;
using RiskConsulting.Application.Scoring.Dtos;
using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Entities.Usuarios;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Tests;

// ── Scoring ──────────────────────────────────────────────────────────────────

public class CalcularScoringCommandHandlerTests
{
    private readonly Mock<IScoringRepository>    _scoringRepo    = new();
    private readonly Mock<IFormularioRepository> _formularioRepo = new();

    private CalcularScoringCommandHandler CrearHandler() =>
        new(_scoringRepo.Object, _formularioRepo.Object);

    private static CalcularScoringCommand ComandoBase(int mesesMercado = 12) =>
        new(
            IdFormulario:          1,
            MesesMercado:          mesesMercado,
            Nacionalidad:          new ScoringDimensionDto((int)RiesgoEnum.Bajo,   (int)RiesgoEnum.Bajo),
            AnalisisPEP:           new ScoringDimensionDto((int)RiesgoEnum.Bajo,   (int)RiesgoEnum.Bajo),
            ListasInternacionales: new ScoringDimensionDto((int)RiesgoEnum.Bajo,   (int)RiesgoEnum.Bajo),
            PrensaNegativa:        new ScoringDimensionDto((int)RiesgoEnum.Bajo,   (int)RiesgoEnum.Bajo),
            ActividadEconomica:    new ScoringDimensionDto((int)RiesgoEnum.Bajo,   (int)RiesgoEnum.Bajo),
            TipoSociedad:          new ScoringDimensionDto((int)RiesgoEnum.Bajo,   (int)RiesgoEnum.Bajo),
            Ciudad:                new ScoringDimensionDto((int)RiesgoEnum.Bajo,   (int)RiesgoEnum.Bajo)
        );

    [Fact]
    public async Task Handle_MesesMercadoMenorA6_AntiguedadEsAlto()
    {
        _formularioRepo
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FormularioDatosBasicos { IdFormulario = 1, Documento = "123" });

        _scoringRepo
            .Setup(r => r.UpsertAsync(It.IsAny<Domain.Entities.Scoring.ScoringRiesgo>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = CrearHandler();
        var cmd     = ComandoBase(mesesMercado: 3);  // menos de 6 meses → Alto

        var resultado = await handler.Handle(cmd, CancellationToken.None);

        var factorAntiguedad = resultado.Factores.First(f => f.Factor == "Antigüedad");
        factorAntiguedad.Puntos.Should().Be((int)RiesgoEnum.Alto);
    }

    [Fact]
    public async Task Handle_MesesMercadoIgualOMayor6_AntiguedadEsBajo()
    {
        _formularioRepo
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FormularioDatosBasicos { IdFormulario = 1, Documento = "123" });

        _scoringRepo
            .Setup(r => r.UpsertAsync(It.IsAny<Domain.Entities.Scoring.ScoringRiesgo>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = CrearHandler();
        var cmd     = ComandoBase(mesesMercado: 24);  // >= 6 meses → Bajo

        var resultado = await handler.Handle(cmd, CancellationToken.None);

        var factorAntiguedad = resultado.Factores.First(f => f.Factor == "Antigüedad");
        factorAntiguedad.Puntos.Should().Be((int)RiesgoEnum.Bajo);
    }

    [Fact]
    public async Task Handle_TodosLosDimensionesBajos_NivelRiesgoBajo()
    {
        _formularioRepo
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FormularioDatosBasicos { IdFormulario = 1, Documento = "123" });

        _scoringRepo
            .Setup(r => r.UpsertAsync(It.IsAny<Domain.Entities.Scoring.ScoringRiesgo>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var resultado = await CrearHandler().Handle(ComandoBase(12), CancellationToken.None);

        resultado.NivelRiesgo.Should().Be("BAJO");
        resultado.PuntajeTotal.Should().Be((int)RiesgoEnum.Bajo);
    }

    [Fact]
    public async Task Handle_FormularioNoExiste_LanzaNotFoundException()
    {
        _formularioRepo
            .Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((FormularioDatosBasicos?)null);

        var cmd = ComandoBase() with { IdFormulario = 99 };

        await CrearHandler()
            .Invoking(h => h.Handle(cmd, CancellationToken.None))
            .Should().ThrowAsync<NotFoundException>();
    }
}

// ── Login ─────────────────────────────────────────────────────────────────────

public class LoginCommandHandlerTests
{
    private readonly Mock<IUsuarioRepository>       _usuarioRepo       = new();
    private readonly Mock<IRefreshTokenRepository>  _refreshTokenRepo  = new();
    private readonly Mock<IPasswordHasher>          _passwordHasher    = new();
    private readonly Mock<IJwtTokenService>         _jwtTokenService   = new();

    private LoginCommandHandler CrearHandler() =>
        new(_usuarioRepo.Object, _refreshTokenRepo.Object,
            _passwordHasher.Object, _jwtTokenService.Object,
            NullLogger<LoginCommandHandler>.Instance);

    [Fact]
    public async Task Handle_CredencialesValidasUsuarioInterno_RetornaAuthResponse()
    {
        var usuario = new Usuario
        {
            IdUsuario      = 1,
            Usuario1       = "admin",
            NombreCompleto = "Administrador",
            Email          = "admin@test.com",
            PasswordHash   = "hash-bcrypt",
            IdRol          = (int)RolEnum.Administrador,
            Activo         = true,
        };

        _usuarioRepo.Setup(r => r.GetByUsuarioNameAsync("admin", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(usuario);
        _passwordHasher.Setup(p => p.Verificar("pass123", "hash-bcrypt")).Returns(true);
        _jwtTokenService.Setup(j => j.GenerarAccessToken(1, "Administrador", "admin@test.com", RolEnum.Administrador))
                        .Returns("access-token");
        _jwtTokenService.Setup(j => j.GenerarRefreshToken()).Returns("refresh-token");
        _refreshTokenRepo.Setup(r => r.AddAsync(It.IsAny<Domain.Entities.Usuarios.RefreshToken>(), It.IsAny<CancellationToken>()))
                         .Returns(Task.CompletedTask);
        _usuarioRepo.Setup(r => r.UpdateAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()))
                    .Returns(Task.CompletedTask);

        var resultado = await CrearHandler().Handle(
            new LoginCommand("admin", "pass123"), CancellationToken.None);

        resultado.AccessToken.Should().Be("access-token");
        resultado.Perfil.Rol.Should().Be("Administrador");
        resultado.Perfil.EsUsuarioInterno.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ContrasenaIncorrecta_LanzaAccesoNoAutorizadoException()
    {
        var usuario = new Usuario
        {
            IdUsuario    = 1,
            Usuario1     = "admin",
            PasswordHash = "hash-bcrypt",
            Activo       = true,
        };

        _usuarioRepo.Setup(r => r.GetByUsuarioNameAsync("admin", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(usuario);
        _passwordHasher.Setup(p => p.Verificar("wrong", "hash-bcrypt")).Returns(false);

        await CrearHandler()
            .Invoking(h => h.Handle(new LoginCommand("admin", "wrong"), CancellationToken.None))
            .Should().ThrowAsync<AccesoNoAutorizadoException>();
    }

    [Fact]
    public async Task Handle_UsuarioInactivo_LanzaAccesoNoAutorizadoException()
    {
        var usuario = new Usuario
        {
            IdUsuario    = 1,
            Usuario1     = "admin",
            PasswordHash = "hash-bcrypt",
            Activo       = false,
        };

        _usuarioRepo.Setup(r => r.GetByUsuarioNameAsync("admin", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(usuario);
        _passwordHasher.Setup(p => p.Verificar("pass123", "hash-bcrypt")).Returns(true);

        await CrearHandler()
            .Invoking(h => h.Handle(new LoginCommand("admin", "pass123"), CancellationToken.None))
            .Should().ThrowAsync<AccesoNoAutorizadoException>();
    }

    [Fact]
    public async Task Handle_UsuarioNoExisteEnNingunaTabla_LanzaAccesoNoAutorizadoException()
    {
        _usuarioRepo.Setup(r => r.GetByUsuarioNameAsync("noexiste", It.IsAny<CancellationToken>()))
                    .ReturnsAsync((Usuario?)null);
        _usuarioRepo.Setup(r => r.GetByIdentificacionAsync("noexiste", It.IsAny<CancellationToken>()))
                    .ReturnsAsync((UsuarioExterno?)null);

        await CrearHandler()
            .Invoking(h => h.Handle(new LoginCommand("noexiste", "pass"), CancellationToken.None))
            .Should().ThrowAsync<AccesoNoAutorizadoException>();
    }
}

// ── CrearFormulario ───────────────────────────────────────────────────────────

public class CrearFormularioCommandHandlerTests
{
    private readonly Mock<IFormularioRepository> _formularioRepo = new();

    private CrearFormularioCommandHandler CrearHandler() =>
        new(_formularioRepo.Object, NullLogger<CrearFormularioCommandHandler>.Instance);

    private static CrearFormularioCommand ComandoValido() =>
        new(IdTipoFormulario:  1,
            IdTipoPersona:     1,
            Documento:         "1234567890",
            IdTipoDocumento:   1,
            IdUsuarioCreador:  5);

    [Fact]
    public async Task Handle_DocumentoNuevo_CreaFormularioEnEstadoGuardado()
    {
        _formularioRepo
            .Setup(r => r.ExisteDocumentoActivoAsync("1234567890", 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _formularioRepo
            .Setup(r => r.AddAsync(It.IsAny<FormularioDatosBasicos>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((FormularioDatosBasicos f, CancellationToken _) =>
            {
                f.IdFormulario = 42;
                return f;
            });

        var resultado = await CrearHandler().Handle(ComandoValido(), CancellationToken.None);

        resultado.IdFormulario.Should().Be(42);
        resultado.Estado.Should().Be(EstadoFormularioEnum.Guardado.ToString());
    }

    [Fact]
    public async Task Handle_DocumentoDuplicado_LanzaDocumentoDuplicadoException()
    {
        _formularioRepo
            .Setup(r => r.ExisteDocumentoActivoAsync("1234567890", 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await CrearHandler()
            .Invoking(h => h.Handle(ComandoValido(), CancellationToken.None))
            .Should().ThrowAsync<DocumentoDuplicadoException>();
    }
}
