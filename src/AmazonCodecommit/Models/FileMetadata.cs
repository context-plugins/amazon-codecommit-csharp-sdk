using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record FileMetadata
{
    /// <summary>
    /// The full path to the file to be added or updated, including the name of the file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("absolutePath")]
    public string? AbsolutePath { get; init; }

    /// <summary>
    /// The blob ID that contains the file information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blobId")]
    public string? BlobId { get; init; }

    /// <summary>
    /// The extrapolated file mode permissions for the file. Valid values include EXECUTABLE and NORMAL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileMode")]
    public FileMode? FileMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
