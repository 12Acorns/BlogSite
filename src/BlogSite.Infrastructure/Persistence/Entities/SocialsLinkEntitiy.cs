namespace BlogSite.Infrastructure.Persistence.Entities;

public class SocialsLinkEntitiy
{
	public int SocialsLinkEntitiyId { get; set; }
	public string DisplayName { get; set; } = null!;
	public Uri SocialPath { get; set; } = null!;
	public Uri IconPath { get; set; } = null!;
}
