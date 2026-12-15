namespace BlogSite.Infrastructure.Persistence.Entities;

public class ExternalLinkEntity
{
	public Guid ExternalLinkEntityId { get; set; } = Guid.CreateVersion7();
	public string DisplayName { get; set; } = null!;
	public Uri SocialPath { get; set; } = null!;
	public Uri IconPath { get; set; } = null!;
}
