namespace Billify.Domain.Errors;

public static class CustomerAccountErrors
{
    public static AppError NotFound(long id) => new(
        "CUSTOMER_NOT_FOUND",
        $"Customer account #{id} was not found.",
        $"حساب العميل رقم {id} غير موجود.");

    public static AppError AlreadyExists(string email) => new(
        "CUSTOMER_ALREADY_EXISTS",
        $"A customer with email '{email}' already exists.",
        $"يوجد عميل مسجل بالبريد الإلكتروني '{email}' بالفعل.");

    public static AppError Suspended => new(
        "CUSTOMER_SUSPENDED",
        "Cannot perform this operation on a suspended customer account.",
        "لا يمكن تنفيذ هذه العملية على حساب عميل موقوف.");

    public static AppError CreditLimitExceeded(decimal limit) => new(
        "CUSTOMER_CREDIT_LIMIT_EXCEEDED",
        $"This operation would exceed the customer's credit limit of {limit:C}.",
        $"هذه العملية ستتجاوز الحد الائتماني للعميل البالغ {limit:C}.");

    public static AppError InvalidStatus(string currentStatus) => new(
        "CUSTOMER_INVALID_STATUS",
        $"Customer account has an invalid status: '{currentStatus}'.",
        $"حالة حساب العميل غير صالحة: '{currentStatus}'.");
}
