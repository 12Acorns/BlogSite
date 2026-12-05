using BlogSite.Abstractions.Content;
using BlogSite.Abstractions.Content.Blog;
using BlogSite.Abstractions.Content.Location;
using BlogSite.Infrastructure.Blog.File;
using BlogSite.Infrastructure.Content;
using Microsoft.Extensions.DependencyInjection;

namespace BlogSite.Infrastructure.Extensions;

public static class ServiceRegistrationExtension
{
	extension(IServiceCollection collection)
	{
		public IServiceCollection AddBlogInfrastructure()
		{
			collection.AddOptions<ContentOptions>()
				.BindConfiguration(ContentOptions.SectionName)
				.ValidateDataAnnotations()
				.ValidateOnStart()
				.Validate(content => 
					Path.Combine(content.RootPath, content.PostsDirectory)
						.StartsWith(content.RootPath, StringComparison.Ordinal) &&
					Path.Combine(content.RootPath, content.AssetsDirectory)
						.StartsWith(content.RootPath, StringComparison.Ordinal));
			collection.AddSingleton<IContentSource, FileContentSource>();
			collection.AddSingleton<IContentParser<BlogContent>, BlogContentParser>();
			return collection;
		}
	}
}
