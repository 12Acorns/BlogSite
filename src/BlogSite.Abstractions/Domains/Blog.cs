namespace BlogSite.Abstractions.Domains;

public sealed record Blog(
	IReadOnlyList<Profile> Authors, 
	string Title,
	IReadOnlyList<string> Tags, 
	Uri BlogPath);
