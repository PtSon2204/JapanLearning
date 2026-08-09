using JapanLearning.Application.Interfaces;

namespace JapanLearning.Infastructure.Messaging
{
    public class RabbitMQPublisher : IMessagePublisher
    {
        public Task PublishAsync<T>(T message, string exchange, string routingKey, CancellationToken ct = default) where T : class => throw new NotImplementedException();
    }
}
