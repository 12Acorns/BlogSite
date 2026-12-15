using BlogSite.Core;
using BlogSite.Infrastructure;

namespace BlogSite.Api;

public class Program
{
	private const string GetPostsEndpointName = "GetPosts";
	private const string GetPostEndpointName = "GetPost";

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
			.WithName(GetPostsEndpointName);

		app.MapGet("api/authors/{handle}/posts/{slugOrGuid}", (string handle, string slugOrGuid) => 
			$"Requested post '{slugOrGuid}' from Author @{handle}")
			.WithName(GetPostEndpointName);

		app.Run();
	}
}
