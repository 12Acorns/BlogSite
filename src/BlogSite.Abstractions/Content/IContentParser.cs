namespace BlogSite.Abstractions.Content;

public interface IContentParser<TContent>
{
	public ValueTask<TContent> FetchAsync(Stream content, CancellationToken cancellationToken);
}