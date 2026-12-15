using BlogSite.Domain.Authors;
using BlogSite.Domain.Links;
using System.ComponentModel.DataAnnotations;

namespace BlogSite.Infrastructure.Persistence.Entities;

public class ProfileEntity
{
	public Guid ProfileEntityId { get; set; } = Guid.CreateVersion7();
	[MaxLength(36)] public required string Name { get; set; }
	[MaxLength(12)] public required string Handle { get; set; }
	[MaxLength(1500)] public string Description { get; set; } = "";
	public required ProfileIcon ProfileIcon { get; set; }
	public List<string> Pronouns { get; set; } = [];
	public List<ExternalLink> ExternalLinks { get; set; } = [];
	public List<PostEntity> Blogs { get; set; } = [];
}