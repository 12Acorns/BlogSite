using BlogSite.Core;
using BlogSite.Infrastructure;

namespace BlogSite.Api;

public class Program
{
	private const string GET_BLOGS_ENDPOINT_NAME = "GetBlogs";
	private const string GET_BLOG_ENDPOINT_NAME = "GetBlog";

	public static void Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		var connectionString =
			(builder.Environment.IsDevelopment() 
			? builder.Configuration.GetConnectionString("DevelopmentConnectionString")
			: builder.Configuration.GetConnectionString("ProductionConnectionString"))
			?? throw new NullReferenceException("Connection string is null");

		builder.Services
			.AddBlogInfrastructure(connectionString)
			.AddBlogCore()
			.AddLogging();

		var app = builder.Build();

		if(app.Environment.IsDevelopment())
		{
			app.UseHttpsRedirection();
		}

		app.Map("/", () => "Home");

		app.MapGet("/blogs", () => "No blogs")
			.WithName(GET_BLOGS_ENDPOINT_NAME);

		app.MapGet("/blogs/{blob}", (string blob) => $"Requested blog {blob}").WithName(GET_BLOG_ENDPOINT_NAME);

		app.Run();
	}
}
