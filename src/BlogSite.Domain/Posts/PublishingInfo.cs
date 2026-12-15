namespace BlogSite.Domain.Posts;

public sealed record PublishingInfo(DateTimeOffset PublishedAt, IReadOnlyList<TimeSpan> UpdateOffsetsSincePublished);