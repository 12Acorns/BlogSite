using Markdig;
using Markdig.Extensions.Yaml;
using System.Diagnostics.CodeAnalysis;
using Markdig.Syntax;

namespace BlogSite.Abstractions.Content;

public sealed class PostContent
{
	private readonly MarkdownPipeline _pipeline;

	public PostContent(MarkdownDocument document, MarkdownPipeline pipeline)
	{
		Document = document;
		_pipeline = pipeline;
	}

	public MarkdownDocument Document { get; }

	public string ToHtml() => Document.ToHtml(_pipeline);
	public bool TryGetYamlFrontMatter([NotNullWhen(true)] out YamlFrontMatterBlock? yaml)
	{
		yaml = Document.Descendants<YamlFrontMatterBlock>().FirstOrDefault();
		return yaml is not null;
	}
}
