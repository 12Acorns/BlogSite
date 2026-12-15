using BlogSite.Abstractions.Content;
using Markdig;
using System.Text;

namespace BlogSite.Infrastructure.Posts;

internal sealed class PostContentParser : IContentParser<PostContent?>
{
	private readonly MarkdownPipeline _pipeline;

	public PostContentParser()
	{
		_pipeline = new MarkdownPipelineBuilder()
			.UseYamlFrontMatter()
			.Build();
	}

	public async ValueTask<PostContent?> FetchAsync(Stream contentStream, CancellationToken cancellationToken)
	{
		try
		{
			using var reader = new StreamReader(contentStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, 
				bufferSize: 1024, leaveOpen: true);
			var content = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
			var document = Markdown.Parse(content, _pipeline);
			return new PostContent(document, _pipeline);
		}
		catch
		{
			return null;
		}
	}
}
