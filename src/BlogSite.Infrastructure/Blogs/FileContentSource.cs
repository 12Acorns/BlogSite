using BlogSite.Abstractions.Content;
using BlogSite.Infrastructure.Content;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BlogSite.Infrastructure.Blogs;

public sealed class FileContentSource : IContentSource
{
	private readonly string _postsRoot;
	private readonly ILogger<FileContentSource> _logger;

	public FileContentSource(ILogger<FileContentSource> logger, IOptions<ContentOptions> options)
	{
		var o = options.Value;
		var root = Path.GetFullPath(o.RootPath, AppContext.BaseDirectory);
		PathGuard.TryResolve(root, o.PostsDirectory, out var posts);
		_postsRoot = posts!;
		_logger = logger;
	}

	public Stream? Fetch(string relativePath)
	{
		if(!PathGuard.TryResolve(_postsRoot, relativePath, out var full))
		{
			throw new ArgumentException("Path escapes the posts directory.", nameof(relativePath));
		}
		try
		{
			return new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous | FileOptions.SequentialScan);
		}
		catch(Exception e) when(e is FileNotFoundException or DirectoryNotFoundException)
		{
			_logger.LogError(e, "Failed to fetch file from {path}", full);
			return null;
		}
		catch(Exception e)
		{
			_logger.LogError(e, "Failed to fetch file from {path}", full);
			throw;
		}
	}
}
