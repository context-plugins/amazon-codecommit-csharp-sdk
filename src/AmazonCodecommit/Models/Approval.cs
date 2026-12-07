using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record Approval
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userArn")]
    public string? UserArn { get; init; }

    /// <summary>
    /// The state of the approval, APPROVE or REVOKE. REVOKE states are not stored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalState")]
    public ApprovalState? ApprovalState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
