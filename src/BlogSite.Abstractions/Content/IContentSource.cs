namespace BlogSite.Abstractions.Content;

public interface IContentSource
{
	/// <summary>
	/// Fetches data from a path provided.
	/// </summary>
	/// <returns>A readable stream to the file. Needs to be disposed by caller.</returns>
	public Stream? Fetch(string relativePath);
}
