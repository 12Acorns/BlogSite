using BlogSite.Domain.Authors;

namespace BlogSite.Domain.Posts;

public sealed record Post(
	IReadOnlyList<Profile> Authors, 
	string Title,
	IReadOnlyList<string> Tags,
	Uri PostPath);
