using FirstAllyBanking.Infrastructure.Services.Interface;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace FirstAllyBanking.Infrastructure.Services.Implementation
{
    public class RedisCacheService : IRedisCacheService
    {
        private readonly IDistributedCache _cache;

        public RedisCacheService(IDistributedCache cache)
        {
            _cache = cache;
        }
        public T? GetData<T>(string key)
        {
            var data = _cache.GetString(key);
            if (data == null)
            {
                return default;
            }
            try
            {
                return JsonSerializer.Deserialize<T>(data);
            }
            catch (Exception)
            {
                // Handle deserialization errors if necessary
                return default;
            }
        }

        public void SetData<T>(string key, T data)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1) // Set expiration time as needed
            };
            try
            {
                var jsonData = JsonSerializer.Serialize(data);
                _cache.SetString(key, jsonData, options);
            }
            catch (Exception ex)
            {
                // Handle serialization errors if necessary
                throw new InvalidOperationException("Failed to set data in Redis cache.", ex);
            }
        }
    }
}
