using JapanLearning.Application.Interfaces;

namespace JapanLearning.Infastructure.Caching
{
    public class RedisCacheService : ICacheService
    {
        public Task<T?> GetAsync<T>(string key, CancellationToken ct = default) => throw new NotImplementedException();
        public Task RemoveAsync(string key, CancellationToken ct = default) => throw new NotImplementedException();
        public Task RemoveByPrefixAsync(string prefix, CancellationToken ct = default) => throw new NotImplementedException();
        public Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken ct = default) => throw new NotImplementedException();
    }
}
