using Microsoft.Extensions.DependencyInjection;

namespace BlogSite.Core;

public static class DependencyInjection
{
	extension(IServiceCollection collection)
	{
		public IServiceCollection AddBlogCore()
		{
			return collection;
		}
	}
}
