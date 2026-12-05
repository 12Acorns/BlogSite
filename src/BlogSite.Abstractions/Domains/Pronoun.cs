namespace BlogSite.Abstractions.Domains;

public sealed record Pronoun(string Identifier)
{
	public static implicit operator Pronoun(string pronoun) => new(pronoun);
}
