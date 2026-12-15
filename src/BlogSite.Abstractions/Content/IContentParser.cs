namespace BlogSite.Abstractions.Content;

public interface IContentParser<TContent>
{
	/// <summary>
	/// Parses a stream into type <typeparamref name="TContent"/>
	/// </summary>
	/// <remarks><paramref name="content"/> is not disposed of when method returns</remarks>
	public ValueTask<TContent?> FetchAsync(Stream content, CancellationToken cancellationToken);
}