namespace Takid.APIs.Errors;

public class ApiResponse
{
    public int StatusCode { get; set; }
    public string? Message { get; set; }

    public ApiResponse(int statusCode, string? message = null)
    {
        StatusCode = statusCode;
        Message = message ?? GetDefaultMessageForStatusCode(statusCode);
    }

    private string? GetDefaultMessageForStatusCode(int statusCode) => statusCode switch
    {
        400 => "Bad Request",
        401 => "You are not authorized",
        403 => "Forbidden",
        404 => "Resource was not found",
        409 => "Conflict - resource already exists",
        500 => "Internal Server Error",
        _ => null
    };
}

public class ApiValidationErrorResponse : ApiResponse
{
    public IEnumerable<string> Errors { get; set; } = new List<string>();

    public ApiValidationErrorResponse() : base(400) { }
}

public class ApiDataResponse<T> : ApiResponse
{
    public T Data { get; set; }

    public ApiDataResponse(T data, string? message = null) : base(200, message)
        => Data = data;
}

public class ApiCreatedResponse<T> : ApiResponse
{
    public T Data { get; set; }

    public ApiCreatedResponse(T data, string? message = null) : base(201, message)
        => Data = data;
}
