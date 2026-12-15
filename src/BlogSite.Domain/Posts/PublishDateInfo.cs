namespace BlogSite.Domain.Posts;

public readonly union PublishDateInfo(Published, PublishedAndUpdated);
public sealed record Published(DateTimeOffset PostedAt);
public sealed record PublishedAndUpdated(DateTimeOffset PublishedAt, List<TimeSpan> UpdateStampsSincePublished);