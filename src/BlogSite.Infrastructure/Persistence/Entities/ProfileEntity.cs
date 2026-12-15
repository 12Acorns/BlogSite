namespace BlogSite.Infrastructure.Persistence.Entities;

public class ProfileEntity
{
	public Guid ProfileEntityId { get; set; } = Guid.CreateVersion7();
	public string Name { get; set; } = null!;
	public string Handle { get; set; } = null!;
	public string Description { get; set; } = null!;
	public ProfileIconEntity ProfileIcon { get; set; } = null!;
	public List<PronounEntity> Pronouns { get; set; } = null!;
	public List<ContactLinkEntity> Contacts { get; set; } = null!;
	public List<SocialsLinkEntitiy> SocialMediaLinks { get; set; } = null!;
}