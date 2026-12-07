using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record ConflictMetadata
{
    /// <summary>
    /// The path of the file that contains conflicts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filePath")]
    public string? FilePath { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileSizes")]
    public FileSizes? FileSizes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileModes")]
    public FileModes? FileModes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectTypes")]
    public ObjectTypes? ObjectTypes { get; init; }

    /// <summary>
    /// The number of conflicts, including both hunk conflicts and metadata conflicts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfConflicts")]
    public int? NumberOfConflicts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isBinaryFile")]
    public IsBinaryFile? IsBinaryFile { get; init; }

    /// <summary>
    /// A boolean value indicating whether there are conflicts in the content of a file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentConflict")]
    public bool? ContentConflict { get; init; }

    /// <summary>
    /// A boolean value indicating whether there are conflicts in the file mode of a file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileModeConflict")]
    public bool? FileModeConflict { get; init; }

    /// <summary>
    /// A boolean value (true or false) indicating whether there are conflicts between the branches in the object type of a file, folder, or submodule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectTypeConflict")]
    public bool? ObjectTypeConflict { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mergeOperations")]
    public MergeOperations? MergeOperations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
