using System.Net;

namespace Billify.Application.Common.Models;

public class ApiResponse<T>
{
    public T? Body { get; set; }
    public int Status { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<ErrorDetail> Errors { get; set; } = [];
    public string? ErrorCode { get; set; }

    public static ApiResponse<T> Success(T data, string description = "Success", int status = 200)
    {
        return new ApiResponse<T>
        {
            Body = data,
            Status = status,
            Description = description
        };
    }

    public static ApiResponse<T> Created(T data, string description = "Created successfully")
    {
        return new ApiResponse<T>
        {
            Body = data,
            Status = 201,
            Description = description
        };
    }

    public static ApiResponse<T> Fail(string errorCode, string description, List<ErrorDetail>? errors = null, int status = 400)
    {
        return new ApiResponse<T>
        {
            Status = status,
            Description = description,
            ErrorCode = errorCode,
            Errors = errors ?? []
        };
    }
}

// Non-generic version for error responses
public class ApiResponse : ApiResponse<object>
{
    public static new ApiResponse Fail(string errorCode, string description, List<ErrorDetail>? errors = null, int status = 400)
    {
        return new ApiResponse
        {
            Status = status,
            Description = description,
            ErrorCode = errorCode,
            Errors = errors ?? []
        };
    }
}

public class ErrorDetail
{
    public string Field { get; set; } = string.Empty;
    public string MessageEn { get; set; } = string.Empty;
    public string MessageAr { get; set; } = string.Empty;
}
