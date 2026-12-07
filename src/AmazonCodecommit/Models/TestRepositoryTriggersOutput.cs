using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record TestRepositoryTriggersOutput
{
    /// <summary>
    /// The list of triggers that were successfully tested. This list provides the names of the triggers that were successfully tested, separated by commas.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("successfulExecutions")]
    public IReadOnlyList<string>? SuccessfulExecutions { get; init; }

    /// <summary>
    /// The list of triggers that were not tested. This list provides the names of the triggers that could not be tested, separated by commas.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedExecutions")]
    public IReadOnlyList<RepositoryTriggerExecutionFailure>? FailedExecutions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TestRepositoryTriggersOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessfulExecutions.ValueEquals(other.SuccessfulExecutions)
            && FailedExecutions.ValueEquals(other.FailedExecutions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessfulExecutions);
        hash.AddValue(FailedExecutions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
