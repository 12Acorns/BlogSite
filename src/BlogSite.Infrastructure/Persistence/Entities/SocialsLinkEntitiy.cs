namespace BlogSite.Infrastructure.Persistence.Entities;

public class SocialsLinkEntitiy
{
	public Guid SocialsLinkEntitiyId { get; set; } = Guid.CreateVersion7();
	public string DisplayName { get; set; } = null!;
	public Uri SocialPath { get; set; } = null!;
	public Uri IconPath { get; set; } = null!;
}
