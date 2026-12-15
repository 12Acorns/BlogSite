namespace BlogSite.Infrastructure.Persistence.Entities;

public class BlogEntity
{
	public int BlogEntityId { get; set; }
	public Guid Reference { get; set; }
	public List<ProfileEntity> Authors { get; set; } = null!;
}