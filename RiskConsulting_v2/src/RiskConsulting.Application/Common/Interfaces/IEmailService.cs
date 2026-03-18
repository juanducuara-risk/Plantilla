namespace RiskConsulting.Application.Common.Interfaces;

public interface IEmailService
{
    /// <summary>
    /// Envía un correo. No lanza excepción si falla — registra el error en log.
    /// </summary>
    Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default);
}
