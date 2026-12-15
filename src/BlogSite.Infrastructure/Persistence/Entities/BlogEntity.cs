using System.ComponentModel.DataAnnotations.Schema;

namespace BlogSite.Infrastructure.Persistence.Entities;

public class BlogEntity
{
	[DatabaseGenerated(DatabaseGeneratedOption.None)] public Guid BlogEntityId { get; set; }
	public List<ProfileEntity> Authors { get; set; } = null!;
}