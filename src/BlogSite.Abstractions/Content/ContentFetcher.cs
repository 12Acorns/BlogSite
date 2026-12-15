namespace BlogSite.Abstractions.Content;

public abstract class ContentFetcher<TContent>
{
	public abstract IContentParser<TContent> ContentParser { get; }
	public abstract IContentSource ContentSource { get; }

	public async ValueTask<TContent?> Fetch(string relativePath, CancellationToken token)
	{
		await using var stream = ContentSource.Fetch(relativePath);
		return await ContentParser.FetchAsync(stream, token).ConfigureAwait(false);
	}
}