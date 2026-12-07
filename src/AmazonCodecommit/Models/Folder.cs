using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record Folder
{
    /// <summary>
    /// The full SHA-1 pointer of the tree information for the commit that contains the folder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("treeId")]
    public string? TreeId { get; init; }

    /// <summary>
    /// The fully qualified path of the folder in the repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("absolutePath")]
    public string? AbsolutePath { get; init; }

    /// <summary>
    /// The relative path of the specified folder from the folder where the query originated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relativePath")]
    public string? RelativePath { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
