namespace RiskConsulting.Domain.Exceptions;

public class DocumentoDuplicadoException : Exception
{
    public string ErrorCode { get; } = "DOCUMENTO_DUPLICADO";

    public DocumentoDuplicadoException(string documento)
        : base($"Ya existe un formulario activo con el documento '{documento}'.")
    {
    }
}
