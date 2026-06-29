using System.Net;
using System.Text.Json;
using Billify.Application.Common.Exceptions;
using Billify.Application.Common.Models;

namespace Billify.Api.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (BusinessException ex)
        {
            _logger.LogWarning(ex, "Business error: {ErrorCode}", ex.Error.Code);
            var isArabic = IsArabicRequested(context);

            var response = ApiResponse.Fail(
                ex.Error.Code,
                isArabic ? ex.Error.MessageAr : ex.Error.MessageEn,
                status: ex.StatusCode);

            await WriteResponse(context, ex.StatusCode, response);
        }
        catch (FluentValidation.ValidationException ex)
        {
            _logger.LogWarning(ex, "Validation failed.");
            var isArabic = IsArabicRequested(context);

            var errors = ex.Errors.Select(e => new ErrorDetail
            {
                Field = e.PropertyName,
                MessageEn = e.ErrorMessage,
                MessageAr = e.ErrorMessage // FluentValidation messages stay as-is
            }).ToList();

            var response = ApiResponse.Fail(
                "VALIDATION_FAILED",
                isArabic ? "فشل التحقق من البيانات." : "Validation failed.",
                errors,
                422);

            await WriteResponse(context, 422, response);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access.");
            var isArabic = IsArabicRequested(context);

            var response = ApiResponse.Fail(
                "UNAUTHORIZED",
                isArabic ? "غير مصرح لك بالوصول." : "Unauthorized access.",
                status: 401);

            await WriteResponse(context, 401, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception.");
            var isArabic = IsArabicRequested(context);

            var response = ApiResponse.Fail(
                "INTERNAL_ERROR",
                isArabic ? "حدث خطأ غير متوقع. يرجى المحاولة لاحقاً." : "An unexpected error occurred. Please try again later.",
                status: 500);

            await WriteResponse(context, 500, response);
        }
    }

    private static bool IsArabicRequested(HttpContext context)
    {
        var acceptLang = context.Request.Headers["Accept-Language"].ToString();
        return acceptLang.Contains("ar", StringComparison.OrdinalIgnoreCase);
    }

    private static async Task WriteResponse(HttpContext context, int statusCode, object response)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        });
        await context.Response.WriteAsync(json);
    }
}
