using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record GetRepositoryTriggersOutput
{
    /// <summary>
    /// The system-generated unique ID for the trigger.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationId")]
    public string? ConfigurationId { get; init; }

    /// <summary>
    /// The JSON block of configuration information for each trigger.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggers")]
    public IReadOnlyList<RepositoryTrigger>? Triggers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetRepositoryTriggersOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConfigurationId.ValueEquals(other.ConfigurationId)
            && Triggers.ValueEquals(other.Triggers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConfigurationId);
        hash.AddValue(Triggers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
