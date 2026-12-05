using System.ComponentModel.DataAnnotations;

namespace BlogSite.Infrastructure.Content;

public sealed class ContentOptions
{
	public const string SectionName = "Content";

	[Required] public string RootPath { get; init; } = "";
	public string PostsDirectory { get; init; } = "posts";
	public string AssetsDirectory { get; init; } = "assets";
}