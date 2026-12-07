using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.CommentApi;

/// <summary>
/// The inputs of the GetComment operation.
/// </summary>
public sealed record GetCommentRequest
{
    public required XAmzTargetAwsCodeCommitCommentApi XAmzTarget { get; init; }
}
