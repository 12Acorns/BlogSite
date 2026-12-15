using BlogSite.Abstractions.Content;

namespace BlogSite.Infrastructure.Posts;

public sealed class PostFetcher : ContentFetcher<PostContent?>
{
	public override IContentParser<PostContent?> ContentParser { get; }
	public override IContentSource ContentSource { get; }

	public PostFetcher(IContentSource contentSource, IContentParser<PostContent?> contentParser)
	{
		ContentSource = contentSource;
		ContentParser = contentParser;
	}
}
