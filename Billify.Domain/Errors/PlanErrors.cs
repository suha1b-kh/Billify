namespace Billify.Domain.Errors;

public static class PlanErrors
{
    public static AppError NotFound(long id) => new(
        "PLAN_NOT_FOUND",
        $"Plan #{id} was not found.",
        $"الخطة رقم {id} غير موجودة.");

    public static AppError InvalidPrice => new(
        "PLAN_INVALID_PRICE",
        "Plan price must be greater than zero.",
        "يجب أن يكون سعر الخطة أكبر من صفر.");

    public static AppError AlreadyExists(string name) => new(
        "PLAN_ALREADY_EXISTS",
        $"A plan with the name '{name}' already exists.",
        $"يوجد خطة بالاسم '{name}' بالفعل.");
}
