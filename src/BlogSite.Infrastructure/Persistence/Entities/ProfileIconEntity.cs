namespace BlogSite.Infrastructure.Persistence.Entities;

public class ProfileIconEntity
{
	public Guid ProfileIconEntityId { get; set; } = Guid.CreateVersion7();
	public Uri IconPath { get; set; } = null!;
}