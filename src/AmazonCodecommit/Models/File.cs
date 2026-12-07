using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record File
{
    /// <summary>
    /// The blob ID that contains the file information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blobId")]
    public string? BlobId { get; init; }

    /// <summary>
    /// The fully qualified path to the file in the repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("absolutePath")]
    public string? AbsolutePath { get; init; }

    /// <summary>
    /// The relative path of the file from the folder where the query originated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relativePath")]
    public string? RelativePath { get; init; }

    /// <summary>
    /// The extrapolated file mode permissions for the file. Valid values include EXECUTABLE and NORMAL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileMode")]
    public FileModeFile? FileMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
