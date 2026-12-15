using BlogSite.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlogSite.Infrastructure.Persistence;

internal sealed class BlogDbContext : DbContext
{
	public BlogDbContext(DbContextOptions<BlogDbContext> options) : base(options) { }
	public BlogDbContext() { }

	public DbSet<BlogEntity> Blogs { get; set; }
	public DbSet<ProfileEntity> Profiles { get; set; }
}
