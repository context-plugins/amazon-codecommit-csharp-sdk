using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record UpdateRepositoryNameInput
{
    /// <summary>
    /// The current name of the repository.
    /// </summary>
    [JsonPropertyName("oldName")]
    public required string OldName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new name for the repository.
    /// </summary>
    [JsonPropertyName("newName")]
    public required string NewName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
