using BlogSite.Domain.Authors;

namespace BlogSite.Domain.Posts;

public closed record Post(
	IReadOnlyList<Profile> Authors, 
	string Title,
	string Slug,
	IReadOnlyList<string> Tags,
	Uri PostPath);
public sealed record UnPublishedPost(
	IReadOnlyList<Profile> Authors,
	string Title,
	string Slug,
	DateTimeOffset LastEdited,
	IReadOnlyList<string> Tags,
	Uri PostPath) : Post(Authors, Title, Slug, Tags, PostPath);
public sealed record PublishedPost(
	IReadOnlyList<Profile> Authors,
	string Title,
	string Slug,
	PublishingInfo PublishingInfo,
	IReadOnlyList<string> Tags,
	Uri PostPath) : Post(Authors, Title, Slug, Tags, PostPath);