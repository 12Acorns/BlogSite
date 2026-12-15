using BlogSite.Domain.Links;

namespace BlogSite.Domain;

public record Profile(string Name,
					  string Description,
					  Pronoun[] Pronouns,
					  SocialsLink[] SocialLinks,
					  ContactLink[] ContactLinks);
