namespace Billify.Domain.Errors;

public static class InvoiceErrors
{
    public static AppError NotFound(long id) => new(
        "INVOICE_NOT_FOUND",
        $"Invoice #{id} was not found.",
        $"الفاتورة رقم {id} غير موجودة.");

    public static AppError AlreadyPaid => new(
        "INVOICE_ALREADY_PAID",
        "This invoice has already been paid.",
        "هذه الفاتورة مدفوعة بالفعل.");

    public static AppError AlreadyCancelled => new(
        "INVOICE_ALREADY_CANCELLED",
        "This invoice has been cancelled and cannot be modified.",
        "تم إلغاء هذه الفاتورة ولا يمكن تعديلها.");

    public static AppError InvalidStatus(string status) => new(
        "INVOICE_INVALID_STATUS",
        $"Invoice cannot be processed in the current status: '{status}'.",
        $"لا يمكن معالجة الفاتورة في الحالة الحالية: '{status}'.");

    public static AppError NoLines => new(
        "INVOICE_NO_LINES",
        "An invoice must contain at least one line item.",
        "يجب أن تحتوي الفاتورة على بند واحد على الأقل.");

    public static AppError InvalidDueDate => new(
        "INVOICE_INVALID_DUE_DATE",
        "Due date must be in the future.",
        "يجب أن يكون تاريخ الاستحقاق في المستقبل.");

    public static AppError CustomerRequired => new(
        "INVOICE_CUSTOMER_REQUIRED",
        "A valid customer account is required to create an invoice.",
        "يجب تحديد حساب عميل صالح لإنشاء الفاتورة.");
}
