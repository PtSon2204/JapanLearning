namespace JapanLearning.Application.Interfaces
{
    public interface IEmailService
    {
        /// <summary>Gửi email xác nhận đăng ký tài khoản</summary>
        Task SendEmailConfirmationAsync(string toEmail, string toName, string confirmationToken, CancellationToken ct = default);

        /// <summary>Gửi email đặt lại mật khẩu</summary>
        Task SendPasswordResetAsync(string toEmail, string toName, string resetToken, CancellationToken ct = default);

        /// <summary>Gửi email xác nhận thanh toán thành công</summary>
        Task SendPaymentSuccessAsync(string toEmail, string toName, string planName, decimal amount, CancellationToken ct = default);

        /// <summary>Gửi email thông báo chung (dùng cho RabbitMQ consumer)</summary>
        Task SendGenericAsync(string toEmail, string toName, string subject, string htmlBody, CancellationToken ct = default);
    }
}
