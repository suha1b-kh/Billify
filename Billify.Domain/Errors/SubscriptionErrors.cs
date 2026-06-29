namespace Billify.Domain.Errors;

public static class SubscriptionErrors
{
    public static AppError NotFound(long id) => new(
        "SUBSCRIPTION_NOT_FOUND",
        $"Subscription #{id} was not found.",
        $"الاشتراك رقم {id} غير موجود.");

    public static AppError PlanNotFound(long planId) => new(
        "SUBSCRIPTION_PLAN_NOT_FOUND",
        $"Cannot create subscription: Plan #{planId} does not exist.",
        $"لا يمكن إنشاء الاشتراك: الخطة رقم {planId} غير موجودة.");

    public static AppError AlreadyActive => new(
        "SUBSCRIPTION_ALREADY_ACTIVE",
        "This user already has an active subscription to this plan.",
        "هذا المستخدم لديه اشتراك نشط بالفعل في هذه الخطة.");

    public static AppError Expired => new(
        "SUBSCRIPTION_EXPIRED",
        "This subscription has expired.",
        "انتهت صلاحية هذا الاشتراك.");

    public static AppError InvalidStartDate => new(
        "SUBSCRIPTION_INVALID_START_DATE",
        "Subscription start date cannot be in the past.",
        "لا يمكن أن يكون تاريخ بدء الاشتراك في الماضي.");
}
