using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Talabat.core.Services;

namespace Talabat.Services
{
    public class ResponseCacheService : IResponseCasheService
    {
        private readonly IDatabase _database;
        public ResponseCacheService(IConnectionMultiplexer Redis)
        {
            _database = Redis.GetDatabase();
        }
        public async Task CacheResponseAsync(string ChacheKey, object Response, TimeSpan ExpireTime)
        {
            if (Response is null) return;
            var options = new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,

            };

            var SerializedResponse = JsonSerializer.Serialize(Response);
            await _database.StringSetAsync(ChacheKey , SerializedResponse ,ExpireTime);
        }

        public async Task<string?> GetCacheResponse(string CasheKey)
        {
            var CachedResponse = await _database.StringGetAsync(CasheKey);
            if (CachedResponse.IsNullOrEmpty) return null;
            return CachedResponse;
        }
    }
}
