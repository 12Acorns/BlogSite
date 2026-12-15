namespace BlogSite.Infrastructure.Persistence.Entities;

public class ContactLinkEntity
{
	public int ContactLinkEntityId { get; set; }
	public string Label { get; set; } = null!;
	public Uri ContactPath { get; set; } = null!;
	public Uri IconPath { get; set; } = null!;
}
