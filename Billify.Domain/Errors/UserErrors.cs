namespace Billify.Domain.Errors;

public static class UserErrors
{
    public static AppError NotFound(long id) => new(
        "USER_NOT_FOUND",
        $"User #{id} was not found.",
        $"المستخدم رقم {id} غير موجود.");

    public static AppError EmailAlreadyExists(string email) => new(
        "USER_EMAIL_ALREADY_EXISTS",
        $"A user with email '{email}' is already registered.",
        $"يوجد مستخدم مسجل بالبريد الإلكتروني '{email}' بالفعل.");

    public static AppError InvalidCredentials => new(
        "USER_INVALID_CREDENTIALS",
        "Invalid email or password.",
        "البريد الإلكتروني أو كلمة المرور غير صحيحة.");

    public static AppError AccountLocked => new(
        "USER_ACCOUNT_LOCKED",
        "This account has been locked. Please contact support.",
        "تم قفل هذا الحساب. يرجى التواصل مع الدعم.");

    public static AppError Unauthorized => new(
        "USER_UNAUTHORIZED",
        "You are not authorized to perform this action.",
        "غير مصرح لك بتنفيذ هذا الإجراء.");
}
