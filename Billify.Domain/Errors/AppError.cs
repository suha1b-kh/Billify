namespace Billify.Domain.Errors;

public record AppError(string Code, string MessageEn, string MessageAr)
{
    public override string ToString() => $"[{Code}] {MessageEn}";
}
