namespace BlogSite.Abstractions.Content.Location;

public interface IContentSource
{
	public Stream Fetch(string relativePath);
}
