using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RiskConsulting.Application.Common.Interfaces;
using RiskConsulting.Domain.Interfaces;
using RiskConsulting.Infrastructure.Persistence;
using RiskConsulting.Infrastructure.Persistence.Repositories;
using RiskConsulting.Infrastructure.Security;
using RiskConsulting.Infrastructure.Services;

namespace RiskConsulting.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IFormularioRepository, FormularioRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IHistorialFormularioRepository, HistorialFormularioRepository>();
        services.AddScoped<IDeclaracionRepository, DeclaracionRepository>();

        services.AddScoped<IScoringRepository,  ScoringRepository>();

        services.AddScoped<IEmailService,      EmailService>();
        services.AddScoped<IPasswordHasher,    PasswordHasher>();
        services.AddScoped<IJwtTokenService,   JwtTokenService>();
        services.AddScoped<IScoringPdfService,    ScoringPdfService>();
        services.AddScoped<IPdfGeneratorService,  PdfGeneratorService>();
        services.AddScoped<IFileStorageService,   LocalFileStorageService>();

        services.AddHttpClient("Inspektor", client =>
        {
            var urlBase = configuration["Inspektor:UrlBase"];
            if (!string.IsNullOrWhiteSpace(urlBase))
                client.BaseAddress = new Uri(urlBase);
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        services.AddScoped<IInspektorService, InspektorHttpService>();

        services.AddHttpClient("Bizagi", client =>
        {
            var urlBase = configuration["Bizagi:UrlBase"];
            if (!string.IsNullOrWhiteSpace(urlBase))
                client.BaseAddress = new Uri(urlBase);
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        services.AddScoped<IBizagiService, BizagiRestService>();

        return services;
    }
}
