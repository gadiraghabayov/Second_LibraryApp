using System.Text.Json;
using LibraryApp.Api.Services.Interfaces;
using Microsoft.Extensions.Caching.Distributed;

namespace LibraryApp.Api.Services
{
    public class CacheService : ICacheService
    {
        private readonly IDistributedCache _cache;

        public CacheService(IDistributedCache cache)
        {
            _cache = cache; 
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            string? data = await _cache.GetStringAsync(key);

            if (data == null) 
                return default;

            return JsonSerializer.Deserialize<T>(data);
        } 


         
        public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            DistributedCacheEntryOptions options = new DistributedCacheEntryOptions 
            {
                AbsoluteExpirationRelativeToNow = expiry ?? TimeSpan.FromMinutes(5)
            };

            string data = JsonSerializer.Serialize(value);
            await _cache.SetStringAsync(key, data, options);
        }

        public async Task RemoveAsync(string key)
        {
            await _cache.RemoveAsync(key);
        }
    }
}
