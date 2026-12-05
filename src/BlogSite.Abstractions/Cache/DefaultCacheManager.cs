using System.Diagnostics.CodeAnalysis;
using System.Runtime.Caching;

namespace BlogSite.Abstractions.Cache;

public sealed class DefaultCacheManager : ICacheManager
{
	private readonly ObjectCache _cache = MemoryCache.Default;

	public T Get<T>(string key) => (T)_cache[key];
	public bool TryGet<T>(string key, [NotNullWhen(true), MaybeNullWhen(false)] out T? value)
	{
		var item = _cache[key];
		if(item is T tItem)
		{
			value = tItem;
			return true;
		}
		value = default;
		return false;
	}
	public bool TryAdd(string key, object data, TimeSpan expireIn, params ChangeMonitor[] monitors)
	{
		ArgumentNullException.ThrowIfNullOrWhiteSpace(key);
		ArgumentNullException.ThrowIfNull(data);
		CacheItemPolicy policy = new()
		{
			AbsoluteExpiration = DateTimeOffset.UtcNow + expireIn,
			Priority = CacheItemPriority.Default
		};
		if(!_cache.Add(new CacheItem(key, data), policy))
		{
			return false;
		}
		foreach(var monitor in monitors)
		{
			policy.ChangeMonitors.Add(monitor);
		}
		return true;
	}
	public bool TryAdd(string key, object data, TimeSpan expireIn) => TryAdd(key, data, expireIn, []);
	public bool Contains(string key) => _cache.Contains(key);
	public void Remove(string key) => _cache.Remove(key);
	public void Clear()
	{
		foreach(var item in _cache)
		{
			Remove(item.Key);
		}
	}
	public object this[string key, TimeSpan expireIn]
	{
		get => Get<object>(key);
		set => TryAdd(key, value, expireIn);
	}
}