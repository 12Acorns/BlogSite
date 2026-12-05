using BlogSite.Abstractions.Content.Location;
using BlogSite.Infrastructure.Content;

namespace BlogSite.Infrastructure.Blog.File;

internal sealed class FileContentSource : IContentSource
{
	private readonly ContentOptions _contentOptions;

	public FileContentSource(ContentOptions contentOptions)
	{
		_contentOptions = contentOptions;
	}

	public Stream Fetch(string relativePath)
	{
		var rootedPath = Path.Combine(_contentOptions.RootPath, _contentOptions.PostsDirectory, relativePath);
		return new FileStream(rootedPath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous | FileOptions.SequentialScan);
	}
}
