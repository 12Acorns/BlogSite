namespace BlogSite.Infrastructure.Persistence.Entities;

public class ProfileIconEntity
{
	public int ProfileIconEntityId { get; set; }
	public Uri IconPath { get; set; } = null!;
}