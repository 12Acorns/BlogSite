using BlogSite.Abstractions.Content;
using BlogSite.Abstractions.Content.Blog;
using Markdig;

namespace BlogSite.Infrastructure.Blogs;

public class BlogContentParser : IContentParser<BlogContent>
{
	private readonly MarkdownPipeline _pipeline;

	public BlogContentParser()
	{
		_pipeline = new MarkdownPipelineBuilder()
			.UseYamlFrontMatter()
			.Build();
	}

	public async ValueTask<BlogContent> FetchAsync(Stream contentStream, CancellationToken cancellationToken)
	{
		using var reader = new StreamReader(contentStream, true);
		var content = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
		var document = Markdown.Parse(content);
		return new BlogContent(document, _pipeline);
	}
}
