namespace RiskConsulting.Domain.Exceptions;

public class AccesoNoAutorizadoException : Exception
{
    public string ErrorCode { get; } = "FORBIDDEN";

    public AccesoNoAutorizadoException(string mensaje) : base(mensaje)
    {
    }
}
