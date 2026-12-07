using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record Location
{
    /// <summary>
    /// The name of the file being compared, including its extension and subdirectory, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filePath")]
    public string? FilePath { get; init; }

    /// <summary>
    /// The position of a change in a compared file, in line number format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filePosition")]
    public int? FilePosition { get; init; }

    /// <summary>
    /// In a comparison of commits or a pull request, whether the change is in the before or after of that comparison.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relativeFileVersion")]
    public RelativeFileVersion? RelativeFileVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
