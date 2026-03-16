namespace RiskConsulting.Domain.Exceptions;

public class UsuarioNotFoundException : NotFoundException
{
    public UsuarioNotFoundException(string identificador)
        : base("USUARIO_NOT_FOUND", $"El usuario '{identificador}' no existe.")
    {
    }
}
