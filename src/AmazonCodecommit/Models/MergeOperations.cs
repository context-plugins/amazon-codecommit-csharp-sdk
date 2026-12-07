using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record MergeOperations
{
    /// <summary>
    /// The operation (add, modify, or delete) on a file in the source of a merge or pull request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public SourceMergeOperations? Source { get; init; }

    /// <summary>
    /// The operation on a file in the destination of a merge or pull request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destination")]
    public DestinationMergeOperations? Destination { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
