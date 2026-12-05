using Markdig;
using Markdig.Extensions.Yaml;
using Markdig.Syntax;

namespace BlogSite.Abstractions.Content.Blog;

public sealed class BlogContent
{
	private readonly MarkdownPipeline _pipeline;

	public BlogContent(MarkdownDocument document, MarkdownPipeline pipeline)
	{
		Document = document;
		_pipeline = pipeline;
	}

	public MarkdownDocument Document { get; }

	public string ToHtml() => Document.ToHtml(_pipeline);
	public bool TryGetYamlFrontMatter(out YamlFrontMatterBlock? yaml)
	{
		yaml = Document.Descendants<YamlFrontMatterBlock>().FirstOrDefault();
		return yaml is not null;
	}
}
