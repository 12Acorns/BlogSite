using System.Diagnostics.CodeAnalysis;
using System.Runtime.Caching;

namespace BlogSite.Abstractions.Cache;

public interface ICacheManager
{
	public static readonly TimeSpan DefaultCacheTime = TimeSpan.FromMinutes(2);

	T Get<T>(string key);
	bool TryGet<T>(string key, [NotNullWhen(true), MaybeNullWhen(false)] out T? value);
	bool TryAdd(string key, object data, TimeSpan expireIn, params ChangeMonitor[] monitors);
	bool TryAdd(string key, object data, TimeSpan expireIn);
	bool Contains(string key);
	void Remove(string key);
	void Clear();

	public object this[string key, TimeSpan expireIn]
	{
		get;
		set;
	}
}
