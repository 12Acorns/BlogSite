using BlogSite.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlogSite.Infrastructure.Blog;

internal sealed class BlogContext : DbContext
{
	public DbSet<BlogEntity> Blogs { get; set; }
	public DbSet<ProfileEntity> Profiles { get; set; }
}
