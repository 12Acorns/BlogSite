using BlogSite.Core;
using BlogSite.Infrastructure;

namespace BlogSite.Api;

public class Program
{
	private const string GetBlogsEndpointName = "GetBlogs";
	private const string GetBlogEndpointName = "GetBlog";

	public static void Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		var connectionString =
			(builder.Environment.IsDevelopment() 
			? builder.Configuration.GetConnectionString("DevelopmentConnectionString")
			: builder.Configuration.GetConnectionString("ProductionConnectionString"))
			?? throw new InvalidOperationException("Connection string is null");

		builder.Services
			.AddBlogInfrastructure(connectionString)
			.AddBlogCore();

		var app = builder.Build();

		if(app.Environment.IsDevelopment())
		{
			app.UseHttpsRedirection();
		}

		app.MapGet("api/authors/{handle}/posts/", (string handle) => $"No posts published by @{handle}")
			.WithName(GetBlogsEndpointName);

		app.MapGet("api/authors/{handle}/posts/{slugOrGuid}", (string handle, string slugOrGuid) => 
			$"Requested post '{slugOrGuid}' from Author @{handle}")
			.WithName(GetBlogEndpointName);

		app.Run();
	}
}
