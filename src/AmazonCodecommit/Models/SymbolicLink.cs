using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record SymbolicLink
{
    /// <summary>
    /// The blob ID that contains the information about the symbolic link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blobId")]
    public string? BlobId { get; init; }

    /// <summary>
    /// The fully qualified path to the folder that contains the symbolic link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("absolutePath")]
    public string? AbsolutePath { get; init; }

    /// <summary>
    /// The relative path of the symbolic link from the folder where the query originated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relativePath")]
    public string? RelativePath { get; init; }

    /// <summary>
    /// The file mode permissions of the blob that cotains information about the symbolic link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileMode")]
    public FileModeSymbolicLink? FileMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
