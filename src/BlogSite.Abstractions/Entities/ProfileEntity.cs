using BlogSite.Abstractions.Domains;
using BlogSite.Abstractions.Domains.Links;

namespace BlogSite.Abstractions.Entities;

public class ProfileEntity
{
	public int ProfileEntityId { get; set; }
	public string Name { get; set; }
	public string Handle { get; set; }
	public string Description { get; set; }
	public ProfileIcon ProfileIcon { get; set; }
	public Pronoun[] Pronouns { get; set; }
	public ContactLink[] Contacts { get; set; }
	public SocialsLink[] SocialMediaLinks { get; set; }
}
