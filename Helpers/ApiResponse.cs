namespace JobPortal.API.Helpers;

/// <summary>
/// Every endpoint in this API returns this same envelope.
///
/// Why a consistent wrapper?
///   • Frontend always knows where to find the data (response.data)
///   • Frontend always knows where to find errors (response.errors)
///   • No need to check HTTP status AND parse body differently per endpoint
///
/// Example success:
/// {
///   "success": true,
///   "message": "Job created successfully.",
///   "data": { "id": 5, "title": "Senior C# Developer" }
/// }
///
/// Example failure:
/// {
///   "success": false,
///   "message": "Validation failed.",
///   "errors": ["Title is required.", "SalaryMin must be positive."]
/// }
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public IEnumerable<string>? Errors { get; set; }

    // ── Static factory methods ─────────────────────────────────────────────
    // Using factory methods instead of constructors keeps call sites readable:
    //   return Ok(ApiResponse<JobDto>.SuccessResult(dto, "Job created."));
    // vs
    //   return Ok(new ApiResponse<JobDto> { Success = true, Data = dto, ... });

    public static ApiResponse<T> SuccessResult(T data, string message = "Operation successful.")
        => new() { Success = true, Message = message, Data = data };

    public static ApiResponse<T> FailureResult(string message, IEnumerable<string>? errors = null)
        => new() { Success = false, Message = message, Errors = errors };
}

/// <summary>
/// Non-generic version for responses that have no data payload
/// (e.g., DELETE returns 204-like acknowledgement).
/// </summary>
public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public IEnumerable<string>? Errors { get; set; }

    public static ApiResponse SuccessResult(string message = "Operation successful.")
        => new() { Success = true, Message = message };

    public static ApiResponse FailureResult(string message, IEnumerable<string>? errors = null)
        => new() { Success = false, Message = message, Errors = errors };
}
