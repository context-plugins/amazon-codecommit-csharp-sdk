using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the GetCommentReactions operation.
/// </summary>
public sealed record GetCommentReactionsRequest
{
    public required XAmzTargetGetCommentReactions XAmzTarget { get; init; }
}
