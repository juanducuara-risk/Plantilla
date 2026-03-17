namespace RiskConsulting.Domain.Exceptions;

public class ExternalServiceException : Exception
{
    public string ErrorCode { get; }

    public ExternalServiceException(string errorCode, string message)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    public ExternalServiceException(string errorCode, string message, Exception inner)
        : base(message, inner)
    {
        ErrorCode = errorCode;
    }
}
