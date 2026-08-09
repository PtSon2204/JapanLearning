namespace JapanLearning.Application.Interfaces
{
    public interface IPaymentService
    {
        /// <summary>
        /// Tạo mã QR VietQR để người dùng quét thanh toán
        /// </summary>
        Task<PaymentQrResult> GenerateQrCodeAsync(PaymentRequest request, CancellationToken ct = default);

        /// <summary>
        /// Xác thực webhook từ SePay (kiểm tra chữ ký HMAC)
        /// </summary>
        Task<bool> VerifyWebhookSignatureAsync(string rawBody, string signature, CancellationToken ct = default);

        /// <summary>
        /// Xử lý dữ liệu webhook sau khi SePay xác nhận thanh toán thành công
        /// </summary>
        Task<PaymentWebhookResult> HandleWebhookAsync(string rawBody, CancellationToken ct = default);
    }

    public record PaymentRequest(
        Guid OrderId,
        decimal Amount,
        string Description,
        string? ReturnUrl = null);

    public record PaymentQrResult(
        string QrCodeUrl,
        string QrDataUrl,
        string TransactionCode,
        decimal Amount);

    public record PaymentWebhookResult(
        string TransactionCode,
        decimal Amount,
        bool IsSuccess,
        string? ErrorMessage = null);
}
