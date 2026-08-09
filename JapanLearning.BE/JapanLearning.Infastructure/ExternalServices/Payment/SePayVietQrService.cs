using JapanLearning.Application.Interfaces;

namespace JapanLearning.Infastructure.ExternalServices.Payment
{
    public class SePayVietQrService : IPaymentService
    {
        public Task<PaymentQrResult> GenerateQrCodeAsync(PaymentRequest request, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<PaymentWebhookResult> HandleWebhookAsync(string rawBody, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<bool> VerifyWebhookSignatureAsync(string rawBody, string signature, CancellationToken ct = default) => throw new NotImplementedException();
    }
}
