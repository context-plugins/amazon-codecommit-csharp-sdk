using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the PostCommentReply operation.
/// </summary>
public sealed record PostCommentReplyRequest
{
    public required XAmzTargetPostCommentReply XAmzTarget { get; init; }
}
