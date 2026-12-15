using BlogSite.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlogSite.Infrastructure.Persistence;

public sealed class BlogDbContext : DbContext
{
	public BlogDbContext(DbContextOptions<BlogDbContext> options) : base(options) { }
	public BlogDbContext() { }

	public DbSet<BlogEntity> Blogs { get; set; }
	public DbSet<ProfileEntity> Profiles { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<ProfileEntity>()
			.ComplexProperty(p => p.ProfileIcon, b => b.ToJson())
			.ComplexCollection(p => p.ExternalLinks, b => b.ToJson());
	}
}