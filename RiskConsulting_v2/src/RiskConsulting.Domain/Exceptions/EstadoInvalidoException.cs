namespace RiskConsulting.Domain.Exceptions;

public class EstadoInvalidoException : Exception
{
    public string ErrorCode { get; } = "ESTADO_INVALIDO";

    public EstadoInvalidoException(string estadoActual, string accionIntentada)
        : base($"No es posible ejecutar '{accionIntentada}' sobre un formulario en estado '{estadoActual}'.")
    {
    }
}
