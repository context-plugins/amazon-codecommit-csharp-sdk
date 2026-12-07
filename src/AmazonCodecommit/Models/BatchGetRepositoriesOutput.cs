using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record BatchGetRepositoriesOutput
{
    /// <summary>
    /// A list of repositories returned by the batch get repositories operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositories")]
    public IReadOnlyList<RepositoryMetadata>? Repositories { get; init; }

    /// <summary>
    /// Returns a list of repository names for which information could not be found.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositoriesNotFound")]
    public IReadOnlyList<string>? RepositoriesNotFound { get; init; }

    /// <summary>
    /// Returns information about any errors returned when attempting to retrieve information about the repositories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errors")]
    public IReadOnlyList<BatchGetRepositoriesError>? Errors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetRepositoriesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Repositories.ValueEquals(other.Repositories)
            && RepositoriesNotFound.ValueEquals(other.RepositoriesNotFound)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Repositories);
        hash.AddValue(RepositoriesNotFound);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
