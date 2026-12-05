namespace BlogSite.Infrastructure.Entities;

public class BlogEntity
{
	public int BlogEntityId { get; set; }
	public Guid Reference { get; set; }
	public List<ProfileEntity> Authors { get; set; } = null!;
}