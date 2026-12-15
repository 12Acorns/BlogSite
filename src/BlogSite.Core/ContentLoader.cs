using BlogSite.Abstractions.Content;

namespace BlogSite.Core;

public sealed class ContentLoader<TContent>
{
	public IContentParser<TContent> ContentParser { get; }
	public IContentSource ContentSource { get; }

	public ContentLoader(IContentSource contentSource, IContentParser<TContent> contentParser)
	{
		ContentSource = contentSource;
		ContentParser = contentParser;
	}

	public async ValueTask<TContent?> Fetch(string relativePath, CancellationToken token)
	{
		await using var stream = ContentSource.Fetch(relativePath);
		if(stream is null) return default;
		return await ContentParser.FetchAsync(stream, token).ConfigureAwait(false);
	}
}
