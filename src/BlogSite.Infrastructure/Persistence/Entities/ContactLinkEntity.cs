namespace BlogSite.Infrastructure.Persistence.Entities;

public class ContactLinkEntity
{
	public Guid ContactLinkEntityId { get; set; } = Guid.CreateVersion7();
	public string Label { get; set; } = null!;
	public Uri ContactPath { get; set; } = null!;
	public Uri IconPath { get; set; } = null!;
}
