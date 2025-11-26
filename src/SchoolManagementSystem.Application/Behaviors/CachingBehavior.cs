using MediatR;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using SchoolManagementSystem.Application.Interfaces;

namespace SchoolManagementSystem.Application.Behaviors;

public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<CachingBehavior<TRequest, TResponse>> _logger;

    public CachingBehavior(IMemoryCache cache, ILogger<CachingBehavior<TRequest, TResponse>> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is ICacheable cacheable)
        {
            var cacheKey = cacheable.CacheKey;

            if (_cache.TryGetValue(cacheKey, out TResponse cachedResponse))
            {
                _logger.LogDebug("Returning cached response for key: {CacheKey}", cacheKey);
                return cachedResponse;
            }

            var response = await next();

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(cacheable.CacheTimeMinutes));

            _cache.Set(cacheKey, response, cacheOptions);
            _logger.LogDebug("Cached response for key: {CacheKey} for {Minutes} minutes",
                cacheKey, cacheable.CacheTimeMinutes);

            return response;
        }

        return await next();
    }
}

public interface ICacheable
{
    string CacheKey { get; }
    int CacheTimeMinutes { get; }
}