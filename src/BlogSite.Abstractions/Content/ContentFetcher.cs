using BlogSite.Abstractions.Content.Location;

namespace BlogSite.Abstractions.Content;

public abstract class ContentFetcher<TContent>
{
	public abstract IContentParser<TContent> ContentStore { get; }
	public abstract IContentSource ContentDataRetrieval { get; }

	public async ValueTask<TContent?> Fetch(string relativePath, CancellationToken token)
	{
		var stream = ContentDataRetrieval.Fetch(relativePath);
		return await ContentStore.FetchAsync(stream, token).ConfigureAwait(false);
	}
}