using BlogSite.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlogSite.Infrastructure.Persistence;

internal sealed class PostDbContext : DbContext
{
	public PostDbContext(DbContextOptions<PostDbContext> options) : base(options) { }
	public PostDbContext() { }

	public DbSet<PostEntity> Posts { get; set; }
	public DbSet<ProfileEntity> Profiles { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<ProfileEntity>()
			.ComplexProperty(p => p.ProfileIcon, b => b.ToJson())
			.ComplexCollection(p => p.ExternalLinks, b => b.ToJson())
			.HasIndex(p => p.Handle).IsUnique();
	}
}