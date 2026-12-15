using System.Diagnostics.CodeAnalysis;

namespace BlogSite.Infrastructure.Content;

internal static class PathGuard
{
	/// Resolves `relative` under `root`; false if the result escapes root.
	public static bool TryResolve(string root, string relative, [NotNullWhen(true)] out string? full)
	{
		var rootWithSep = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root)) + Path.DirectorySeparatorChar;
		var candidate = Path.GetFullPath(relative, rootWithSep); // collapses ".." and "." segments
		if(candidate.StartsWith(rootWithSep, StringComparison.Ordinal))
		{
			full = candidate;
			return true;
		}
		full = null;
		return false;
	}
}