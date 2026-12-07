using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.CommentApi;

/// <summary>
/// The inputs of the GetCommentsForComparedCommit operation.
/// </summary>
public sealed record GetCommentsForComparedCommitRequest
{
    public required XAmzTargetGetCommentsForComparedCommit XAmzTarget { get; init; }
}
