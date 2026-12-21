using Microsoft.Extensions.Caching.Memory;

namespace FluentlyHttpClient.Caching;

/// <summary>Contract for caching HTTP responses by request hash.</summary>
public interface IResponseCacheService
{
	/// <summary>Get a cached response by hash, or <see langword="null"/> if not found.</summary>
	/// <param name="hash">Request hash.</param>
	/// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
	Task<FluentHttpResponse?> Get(string hash, CancellationToken cancellationToken = default);

	/// <summary>Store a response under the given hash.</summary>
	/// <param name="hash">Request hash.</param>
	/// <param name="response">Response to cache.</param>
	/// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
	Task Set(string hash, FluentHttpResponse response, CancellationToken cancellationToken = default);
}

/// <summary>In-memory implementation of <see cref="IResponseCacheService"/> backed by <see cref="IMemoryCache"/>.</summary>
public class MemoryResponseCacheService : IResponseCacheService
{
	private readonly IMemoryCache _cache;

	/// <summary>Initializes a new instance of <see cref="MemoryResponseCacheService"/>.</summary>
	/// <param name="cache">The memory cache to use.</param>
	public MemoryResponseCacheService(IMemoryCache cache)
	{
		_cache = cache;
	}

	/// <inheritdoc />
	public async Task<FluentHttpResponse?> Get(string hash, CancellationToken cancellationToken = default)
	{
		var result = _cache.Get<FluentHttpResponse>(hash);
		return result != null ? await result.Clone(cancellationToken) : null;
	}

	/// <inheritdoc />
	public Task Set(string hash, FluentHttpResponse response, CancellationToken cancellationToken = default)
	{
		_cache.Set(hash, response);
		return Task.CompletedTask;
	}
}