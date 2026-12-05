using BlogSite.Abstractions.Domains;
using BlogSite.Abstractions.Domains.Links;

namespace BlogSite.Infrastructure.Entities;

public class ProfileEntity
{
	public int ProfileEntityId { get; set; }
	public string Name { get; set; } = null!;
	public string Handle { get; set; } = null!;
	public string Description { get; set; } = null!;
	public ProfileIcon ProfileIcon { get; set; } = null!;
	public List<Pronoun> Pronouns { get; set; } = null!;
	public List<ContactLink> Contacts { get; set; } = null!;
	public List<SocialsLink> SocialMediaLinks { get; set; } = null!;
}
