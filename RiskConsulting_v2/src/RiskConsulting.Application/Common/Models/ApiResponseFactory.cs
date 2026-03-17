namespace RiskConsulting.Application.Common.Models;

public static class ApiResponse
{
    public static ApiResponse<T> Ok<T>(T data, PaginationMeta? pagination = null) =>
        new()
        {
            Success    = true,
            Data       = data,
            Pagination = pagination
        };

    public static ApiResponse<T> Fail<T>(string code, string message) =>
        new()
        {
            Success = false,
            Error   = new ApiError { Code = code, Message = message }
        };

    public static ApiResponse<T> ValidationFail<T>(IDictionary<string, string[]> errors) =>
        new()
        {
            Success = false,
            Error   = new ApiError
            {
                Code             = "VALIDATION_ERROR",
                Message          = "One or more validation errors occurred.",
                ValidationErrors = errors
            }
        };
}
