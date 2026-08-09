using JapanLearning.Application.Interfaces;

namespace JapanLearning.Infastructure.ExternalServices.Email
{
    public class MailKitEmailService : IEmailService
    {
        public Task SendEmailConfirmationAsync(string toEmail, string toName, string confirmationToken, CancellationToken ct = default) => throw new NotImplementedException();
        public Task SendGenericAsync(string toEmail, string toName, string subject, string htmlBody, CancellationToken ct = default) => throw new NotImplementedException();
        public Task SendPasswordResetAsync(string toEmail, string toName, string resetToken, CancellationToken ct = default) => throw new NotImplementedException();
        public Task SendPaymentSuccessAsync(string toEmail, string toName, string planName, decimal amount, CancellationToken ct = default) => throw new NotImplementedException();
    }
}
