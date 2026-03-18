using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using RiskConsulting.Application.Common.Interfaces;

namespace RiskConsulting.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly string _host;
    private readonly int    _port;
    private readonly string _username;
    private readonly string _password;
    private readonly string _from;
    private readonly string _fromName;

    public EmailService(
        IConfiguration         configuration,
        ILogger<EmailService>  logger)
    {
        _logger   = logger;
        _host     = configuration["Email:Host"]     ?? string.Empty;
        _port     = configuration.GetValue<int>("Email:Port", 587);
        _username = configuration["Email:Username"] ?? string.Empty;
        _password = configuration["Email:Password"] ?? string.Empty;
        _from     = configuration["Email:From"]     ?? _username;
        _fromName = configuration["Email:FromName"] ?? "RiskConsulting";
    }

    public async Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_fromName, _from));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = htmlBody };

            using var client = new SmtpClient();
            await client.ConnectAsync(_host, _port, SecureSocketOptions.StartTls, ct);
            await client.AuthenticateAsync(_username, _password, ct);
            await client.SendAsync(message, ct);
            await client.DisconnectAsync(quit: true, ct);

            _logger.LogInformation("Correo enviado. Destinatario: {To}, Asunto: {Subject}", to, subject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error al enviar correo. Destinatario: {To}, Asunto: {Subject}", to, subject);
            // No propagamos la excepción — el envío de correo no es crítico
        }
    }
}
