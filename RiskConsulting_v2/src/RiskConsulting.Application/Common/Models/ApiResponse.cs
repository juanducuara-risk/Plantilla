namespace RiskConsulting.Application.Common.Models;

public sealed class ApiResponse<T>
{
    public bool            Success    { get; init; }
    public T?              Data       { get; init; }
    public ApiError?       Error      { get; init; }
    public PaginationMeta? Pagination { get; init; }
    public string          TraceId    { get; init; } = string.Empty;
    public DateTime        Timestamp  { get; init; } = DateTime.UtcNow;
}
