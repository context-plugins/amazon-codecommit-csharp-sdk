using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record GetDifferencesOutput
{
    /// <summary>
    /// A data type object that contains information about the differences, including whether the difference is added, modified, or deleted (A, D, M).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("differences")]
    public IReadOnlyList<Difference>? Differences { get; init; }

    /// <summary>
    /// An enumeration token that can be used in a request to return the next batch of the results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetDifferencesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Differences.ValueEquals(other.Differences)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Differences);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
