namespace Billify.Domain.Errors;

public static class PaymentErrors
{
    public static AppError InvoiceNotFound(long invoiceId) => new(
        "PAYMENT_INVOICE_NOT_FOUND",
        $"Cannot process payment: Invoice #{invoiceId} was not found.",
        $"لا يمكن معالجة الدفع: الفاتورة رقم {invoiceId} غير موجودة.");

    public static AppError InvoiceAlreadyPaid => new(
        "PAYMENT_INVOICE_ALREADY_PAID",
        "This invoice has already been fully paid.",
        "هذه الفاتورة مدفوعة بالكامل بالفعل.");

    public static AppError InvoiceCancelled => new(
        "PAYMENT_INVOICE_CANCELLED",
        "Cannot pay a cancelled invoice.",
        "لا يمكن دفع فاتورة ملغاة.");

    public static AppError ExceedsOutstanding(decimal amount, decimal outstanding) => new(
        "PAYMENT_EXCEEDS_OUTSTANDING",
        $"Payment amount ({amount:F2}) exceeds the outstanding balance ({outstanding:F2}).",
        $"مبلغ الدفع ({amount:F2}) يتجاوز الرصيد المستحق ({outstanding:F2}).");

    public static AppError DuplicateIdempotencyKey => new(
        "PAYMENT_DUPLICATE",
        "A payment with this idempotency key has already been processed.",
        "تم معالجة دفعة بهذا المفتاح بالفعل.");

    public static AppError InvalidAmount => new(
        "PAYMENT_INVALID_AMOUNT",
        "Payment amount must be greater than zero.",
        "يجب أن يكون مبلغ الدفع أكبر من صفر.");

    public static AppError NotFound(long id) => new(
        "PAYMENT_NOT_FOUND",
        $"Payment #{id} was not found.",
        $"لم يتم العثور على الدفعة رقم {id}.");

    public static AppError AlreadyRefunded => new(
        "PAYMENT_ALREADY_REFUNDED",
        "This payment has already been refunded.",
        "تم استرداد هذه الدفعة بالفعل.");
}
