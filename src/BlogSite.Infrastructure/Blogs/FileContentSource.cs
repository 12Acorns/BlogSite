using BlogSite.Abstractions.Content;
using BlogSite.Infrastructure.Content;
using Microsoft.Extensions.Options;

namespace BlogSite.Infrastructure.Blogs;

public sealed class FileContentSource : IContentSource
{
	private readonly string _postsRoot;

	public FileContentSource(IOptions<ContentOptions> options)
	{
		var o = options.Value;
		var root = Path.GetFullPath(o.RootPath, AppContext.BaseDirectory);
		_postsRoot = Path.GetFullPath(o.PostsDirectory, root) + Path.DirectorySeparatorChar;
	}

	public Stream Fetch(string relativePath)
	{
		var full = Path.Combine(_postsRoot, relativePath);
		if(!full.StartsWith(_postsRoot, StringComparison.Ordinal))
		{
			throw new ArgumentException("Path escapes the posts directory.", nameof(relativePath));
		}
		return new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous | FileOptions.SequentialScan);
	}
}
