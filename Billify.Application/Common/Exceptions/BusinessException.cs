using Billify.Domain.Errors;

namespace Billify.Application.Common.Exceptions;

public class BusinessException : Exception
{
    public AppError Error { get; }
    public int StatusCode { get; }

    public BusinessException(AppError error, int statusCode = 400)
        : base(error.MessageEn)
    {
        Error = error;
        StatusCode = statusCode;
    }
}

public class NotFoundException : BusinessException
{
    public NotFoundException(AppError error) : base(error, 404) { }
}

public class ConflictException : BusinessException
{
    public ConflictException(AppError error) : base(error, 409) { }
}

public class ForbiddenException : BusinessException
{
    public ForbiddenException(AppError error) : base(error, 403) { }
}
