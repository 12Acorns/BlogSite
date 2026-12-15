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
				.Validate(content => 
					Path.Combine(content.RootPath, content.PostsDirectory)
						.StartsWith(content.RootPath, StringComparison.Ordinal) &&
					Path.Combine(content.RootPath, content.AssetsDirectory)
						.StartsWith(content.RootPath, StringComparison.Ordinal),
						"Failed to validate path roots correctly to RootPath!");
			collection.AddSingleton<IContentSource, FileContentSource>();
			collection.AddSingleton<IContentParser<BlogContent>, BlogContentParser>();
			collection.AddDbContext<BlogDbContext>(ctx => {
				ctx.UseNpgsql(connectionString);
			});
			return collection;
		}
	}
}
