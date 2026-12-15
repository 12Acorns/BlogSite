using BlogSite.Abstractions.Content;
using BlogSite.Abstractions.Content.Blog;
using BlogSite.Infrastructure.Blogs;
using BlogSite.Infrastructure.Content;
using BlogSite.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BlogSite.Infrastructure;

public static class DependencyInjection
{
	extension(IServiceCollection collection)
	{
		public IServiceCollection AddBlogInfrastructure(string connectionString)
		{
			collection.AddOptions<ContentOptions>()
				.BindConfiguration(ContentOptions.SectionName)
				.ValidateDataAnnotations()
				.ValidateOnStart()
				.Validate(o =>
				{
					var root = Path.GetFullPath(o.RootPath, AppContext.BaseDirectory);
					return PathGuard.TryResolve(root, o.PostsDirectory, out _)
						&& PathGuard.TryResolve(root, o.AssetsDirectory, out _);
				}, "PostsDirectory and AssetsDirectory must resolve inside Content:RootPath.");
			collection.AddSingleton<IContentSource, FileContentSource>();
			collection.AddSingleton<IContentParser<BlogContent>, BlogContentParser>();
			collection.AddDbContext<BlogDbContext>(ctx => {
				ctx.UseNpgsql(connectionString);
			});
			return collection;
		}
	}
}
