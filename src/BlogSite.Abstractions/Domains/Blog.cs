namespace BlogSite.Abstractions.Domains;

internal sealed record Blog(Author[] Authors, string Title, string[] Tags, Uri BlogPath);
