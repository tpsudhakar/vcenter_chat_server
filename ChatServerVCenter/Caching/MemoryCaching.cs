using ChatServerVCenter.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace ChatServerVCenter.Caching
{
    public class MemoryCaching
    {
        private IMemoryCache _memoryCache;

        public MemoryCaching(IMemoryCache memoryCache) 
        {
            _memoryCache = memoryCache;
        }

        public IntentResult GetIntent(string key)
        {
            IntentResult intentResult = null;
            string result = "";
            if(_memoryCache.TryGetValue(key, out result))
            {
                if(result != null)
                    intentResult = JsonSerializer.Deserialize<IntentResult>(result);
            }

            return intentResult;
        }

        public void SetIntent(string key, IntentResult intent) 
        {
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                SlidingExpiration = TimeSpan.FromMinutes(2),
                Priority = CacheItemPriority.High
            };

            string intentStr = JsonSerializer.Serialize(intent);
            _memoryCache.Set(key, intentStr, cacheOptions);
        }
    }
}
