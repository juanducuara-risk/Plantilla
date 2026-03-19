using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RiskConsulting.API.Middleware;
using RiskConsulting.Application;
using RiskConsulting.Infrastructure;
using RiskConsulting.Infrastructure.Persistence;
using RiskConsulting.Infrastructure.Persistence.Seeders;
using QuestPDF.Infrastructure;
using Serilog;

// ── QuestPDF Community license ────────────────────────────────────────────────
QuestPDF.Settings.License = LicenseType.Community;

// ── Bootstrap logger: captura errores antes de que el host esté listo ─────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Iniciando RiskConsulting.API");

    var builder = WebApplication.CreateBuilder(args);

    // ── Serilog ───────────────────────────────────────────────────────────────
    builder.Host.UseSerilog((context, services, config) => config
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .Enrich.WithEnvironmentName()
        .Enrich.WithProperty("Application", "RiskConsulting.API"));

    // ── Capas de aplicación e infraestructura ─────────────────────────────────
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // ── Manejo global de excepciones ──────────────────────────────────────────
    // ExceptionHandlingMiddleware se registra en el pipeline (ver abajo)

    // ── Controllers ───────────────────────────────────────────────────────────
    builder.Services.AddControllers();

    // ── Autenticación JWT ─────────────────────────────────────────────────────
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer           = true,
                ValidateAudience         = true,
                ValidateLifetime         = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer              = builder.Configuration["Jwt:Issuer"],
                ValidAudience            = builder.Configuration["Jwt:Audience"],
                IssuerSigningKey         = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!))
            };
        });

    // ── Swagger / OpenAPI ─────────────────────────────────────────────────────
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title       = "RiskConsulting API",
            Version     = "v1",
            Description = "API de gestión de formularios KYC - RiskConsulting"
        });

        var securityScheme = new OpenApiSecurityScheme
        {
            Name         = "Authorization",
            Description  = "Ingresa el token JWT con el prefijo Bearer. Ejemplo: Bearer {token}",
            In           = ParameterLocation.Header,
            Type         = SecuritySchemeType.Http,
            Scheme       = "bearer",
            BearerFormat = "JWT",
            Reference    = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id   = JwtBearerDefaults.AuthenticationScheme
            }
        };

        c.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, securityScheme);
        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            { securityScheme, [] }
        });
    });

    var app = builder.Build();

    // ── Swagger UI ────────────────────────────────────────────────────────────
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "RiskConsulting API v1");
            c.RoutePrefix = string.Empty;
        });
    }

    // ── Migraciones y seeding inicial ─────────────────────────────────────────
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();
        await UsuarioSeeder.SeedAsync(db);
    }

    // ── Exception handling (antes de todo el pipeline) ────────────────────────
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    // ── Serilog request logging ───────────────────────────────────────────────
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate =
            "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000}ms";

        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
            diagnosticContext.Set("UserAgent",   httpContext.Request.Headers.UserAgent.ToString());
            diagnosticContext.Set("UserId",      httpContext.User.FindFirst("sub")?.Value ?? "anonymous");
            diagnosticContext.Set("TraceId",     httpContext.TraceIdentifier);
        };
    });

    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "RiskConsulting.API terminó inesperadamente");
}
finally
{
    Log.CloseAndFlush();
}
