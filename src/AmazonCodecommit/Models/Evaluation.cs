using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record Evaluation
{
    /// <summary>
    /// Whether the state of the pull request is approved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approved")]
    public bool? Approved { get; init; }

    /// <summary>
    /// Whether the approval rule requirements for the pull request have been overridden and no longer need to be met.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overridden")]
    public bool? Overridden { get; init; }

    /// <summary>
    /// The names of the approval rules that have had their conditions met.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRulesSatisfied")]
    public IReadOnlyList<string>? ApprovalRulesSatisfied { get; init; }

    /// <summary>
    /// The names of the approval rules that have not had their conditions met.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalRulesNotSatisfied")]
    public IReadOnlyList<string>? ApprovalRulesNotSatisfied { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Evaluation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Approved.ValueEquals(other.Approved)
            && Overridden.ValueEquals(other.Overridden)
            && ApprovalRulesSatisfied.ValueEquals(other.ApprovalRulesSatisfied)
            && ApprovalRulesNotSatisfied.ValueEquals(other.ApprovalRulesNotSatisfied)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Approved);
        hash.AddValue(Overridden);
        hash.AddValue(ApprovalRulesSatisfied);
        hash.AddValue(ApprovalRulesNotSatisfied);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
