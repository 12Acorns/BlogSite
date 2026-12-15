using BlogSite.Domain.Links;

namespace BlogSite.Domain;

public record Profile(string Name,
					  string Description,
					  string Handle,
					  ProfileIcon Icon,
					  Pronoun[] Pronouns,
					  ExternalLink[] ExternalLinks);
