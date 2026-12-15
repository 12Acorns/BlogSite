namespace BlogSite.Infrastructure.Persistence.Entities;

public class PronounEntity
{
	public Guid PronounEntityId { get; set; } = Guid.CreateVersion7();
	public string Identifier { get; set; } = null!;
}
