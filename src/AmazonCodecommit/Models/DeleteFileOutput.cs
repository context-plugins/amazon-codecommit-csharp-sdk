using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record DeleteFileOutput
{
    /// <summary>
    /// The full commit ID of the commit that contains the change that deletes the file.
    /// </summary>
    [JsonPropertyName("commitId")]
    public required string CommitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The blob ID removed from the tree as part of deleting the file.
    /// </summary>
    [JsonPropertyName("blobId")]
    public required string BlobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The full SHA-1 pointer of the tree information for the commit that contains the delete file change.
    /// </summary>
    [JsonPropertyName("treeId")]
    public required string TreeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fully qualified path to the file to be deleted, including the full name and extension of that file.
    /// </summary>
    [JsonPropertyName("filePath")]
    public required string FilePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
