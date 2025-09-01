using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace RegistroUsuarios_JJH.App.Service;

public class CacheService : ICacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<CacheService> _logger;
    private readonly HashSet<string> _cacheKeys;

    public CacheService(IMemoryCache memoryCache, ILogger<CacheService> logger)
    {
        _memoryCache = memoryCache;
        _logger = logger;
        _cacheKeys = new HashSet<string>();
    }
    
    
    public async Task<T?> GetAsync<T>(string key) where T : class
    {
        try
        {
            // Intenta obtener el valor desde la memoria caché usando la key
            if (_memoryCache.TryGetValue(key, out var cachedValue))
            {
                _logger.LogInformation("Get {CacheKey} from cache", key);
                
                // Esto es necesario porque los objetos se guardan en caché como JSON strings
                if (cachedValue is string jsonString)
                    return JsonSerializer.Deserialize<T>(jsonString);
                
                return cachedValue as T;
            }
            
            _logger.LogInformation("Caché miss for {CacheKey}", key);
            return null;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in cacheKey {CacheKey}", key);
            return null;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan expiration) where T : class
    {
        try
        {
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration,
                SlidingExpiration = TimeSpan.FromMinutes(2),
                Priority = CacheItemPriority.Normal
            };

            // serializa los objetos a JSON para la cache
            var jsonString = JsonSerializer.Serialize(value);
            _memoryCache.Set(key, jsonString, options);
                
            lock (_cacheKeys)
                _cacheKeys.Add(key);

            _logger.LogInformation("Cache set for key: {Key}, expiration: {Expiration}", key, expiration);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting cache value for key: {Key}", key);
        }
    }
}