using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record DeleteFileEntry
{
    /// <summary>
    /// The full path of the file to be deleted, including the name of the file.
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
