using BlogSite.Abstractions.Cache;
using System.Runtime.Caching;

namespace BlogSite.Abstractions.Extensions.Cache;

// https://stackoverflow.com/a/17653980
internal static class CacheExtensions
{
	private static readonly SemaphoreSlim _writeSemaphore = new(1, 1);
	extension(ICacheManager manager)
	{
		public T GetOrAdd<T>(string key, Func<T> acquire, params ChangeMonitor[] monitors) =>
			manager.GetOrAdd<T>(key, ICacheManager.DefaultCacheTime, acquire, monitors);
		public T GetOrAdd<T>(string key, TimeSpan cacheTime, Func<T> acquire, params ChangeMonitor[] monitors)
		{
			if(manager.TryGet(key, out T? cached))
			{
				return cached;
			}
			var result = acquire() ?? throw new NullReferenceException("Acquire function returned null");
			manager.TryAdd(key, result, cacheTime, monitors);
			return result;
		}
		public ValueTask<T> GetAndAddAsync<T>(string key, Func<CancellationToken, Task<T>> acquire,
				CancellationToken token = default, params ChangeMonitor[] monitors) =>
			manager.GetAndAddAsync(key, ICacheManager.DefaultCacheTime, acquire, token, monitors);
		public async ValueTask<T> GetAndAddAsync<T>(string key, TimeSpan cacheTime, Func<CancellationToken, Task<T>> acquire,
			 CancellationToken token = default, params ChangeMonitor[] monitors)
		{
			if(manager.TryGet(key, out T? cached))
			{
				return cached;
			}
			await _writeSemaphore.WaitAsync(token).ConfigureAwait(false);
			try
			{
				if(manager.TryGet(key, out cached))
				{
					return cached;
				}
				var result = (await acquire(token).ConfigureAwait(false)) ?? throw new NullReferenceException("Acquire function returned null");
				manager.TryAdd(key, result, cacheTime, monitors);
				return result;
			}
			finally
			{
				_writeSemaphore.Release();
			}
		}
		public ValueTask<T?> GetAndSetIfNotNullAsync<T>(string key, Func<CancellationToken, Task<T>> acquire,
				CancellationToken token = default, params ChangeMonitor[] monitors) =>
			manager.GetAndAddIfNotNullAsync(key, ICacheManager.DefaultCacheTime, acquire, token, monitors);
		public async ValueTask<T?> GetAndAddIfNotNullAsync<T>(string key, TimeSpan cacheTime, Func<CancellationToken, Task<T>> acquire,
			 CancellationToken token = default, params ChangeMonitor[] monitors)
		{
			if(manager.TryGet(key, out T? cached))
			{
				return cached;
			}
			await _writeSemaphore.WaitAsync(token).ConfigureAwait(false);
			try
			{
				if(manager.TryGet(key, out cached))
				{
					return cached;
				}
				var result = await acquire(token).ConfigureAwait(false);
				if(result is not null)
				{
					manager.TryAdd(key, result, cacheTime, monitors);
				}
				return result;
			}
			finally
			{
				_writeSemaphore.Release();
			}
		}
	}
}
