namespace Billify.Domain.Errors;

public static class ServiceErrors
{
    public static AppError NotFound(long id) => new(
        "SERVICE_NOT_FOUND",
        $"Service #{id} was not found.",
        $"الخدمة رقم {id} غير موجودة.");

    public static AppError Inactive(long id) => new(
        "SERVICE_INACTIVE",
        $"Service #{id} is inactive and cannot be used.",
        $"الخدمة رقم {id} غير نشطة ولا يمكن استخدامها.");

    public static AppError NotFoundOrInactive(IEnumerable<long> ids) => new(
        "SERVICE_NOT_FOUND_OR_INACTIVE",
        $"Services not found or inactive: {string.Join(", ", ids)}.",
        $"خدمات غير موجودة أو غير نشطة: {string.Join(", ", ids)}.");

    public static AppError InvalidPricingType => new(
        "SERVICE_INVALID_PRICING_TYPE",
        "Pricing type must be either 'Flat' or 'UsageBased'.",
        "يجب أن يكون نوع التسعير إما 'ثابت' أو 'حسب الاستخدام'.");

    public static AppError AlreadyExists(string name) => new(
        "SERVICE_ALREADY_EXISTS",
        $"A service with the name '{name}' already exists.",
        $"يوجد خدمة بالاسم '{name}' بالفعل.");
}
