using BlogSite.Abstractions.Domains.Links;

namespace BlogSite.Abstractions.Domains;

public record Profile(string Name,
					  string Description,
					  Pronoun[] Pronouns,
					  SocialsLink[] SocialLinks,
					  ContactLink[] ContactLinks);
