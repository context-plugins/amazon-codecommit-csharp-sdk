using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record PutFileOutput
{
    /// <summary>
    /// The full SHA ID of the commit that contains this file change.
    /// </summary>
    [JsonPropertyName("commitId")]
    public required string CommitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the blob, which is its SHA-1 pointer.
    /// </summary>
    [JsonPropertyName("blobId")]
    public required string BlobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The full SHA-1 pointer of the tree information for the commit that contains this file change.
    /// </summary>
    [JsonPropertyName("treeId")]
    public required string TreeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
