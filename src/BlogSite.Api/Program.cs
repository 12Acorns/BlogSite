namespace BlogSite.Api;

public class Program
{
	private const string HOME_ENDPOINT_NAME = "Home";
	private const string GET_BLOGS_ENDPOINT_NAME = "GetBlogs";
	private const string GET_BLOG_ENDPOINT_NAME = "GetBlog";

	public static void Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);
		var app = builder.Build();

		app.UseHttpsRedirection();

		app.Map("/", () => Results.RedirectToRoute("Home", permanent: true, preserveMethod: true));

		app.Map("/home", () => "Home")
			.WithName(HOME_ENDPOINT_NAME);

		app.MapGet("/blogs", () => "No blogs")
			.WithName(GET_BLOGS_ENDPOINT_NAME);

		app.MapGet("/blogs/{id}", (int id) => {
			return $"Requested blog {id}";
		})
			.WithName(GET_BLOG_ENDPOINT_NAME);

		app.Run();
	}
}
