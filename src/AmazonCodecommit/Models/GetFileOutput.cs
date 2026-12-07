using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record GetFileOutput
{
    /// <summary>
    /// The full commit ID of the commit that contains the content returned by GetFile.
    /// </summary>
    [JsonPropertyName("commitId")]
    public required string CommitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The blob ID of the object that represents the file content.
    /// </summary>
    [JsonPropertyName("blobId")]
    public required string BlobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fully qualified path to the specified file. Returns the name and extension of the file.
    /// </summary>
    [JsonPropertyName("filePath")]
    public required string FilePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The extrapolated file mode permissions of the blob. Valid values include strings such as EXECUTABLE and not numeric values. The file mode permissions returned by this API are not the standard file mode permission values, such as 100644, but rather extrapolated values. See the supported return values.
    /// </summary>
    [JsonPropertyName("fileMode")]
    public required FileModeAwsCodeCommitFileApi FileMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The size of the contents of the file, in bytes.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public required int FileSize { get; init; }

    /// <summary>
    /// The base-64 encoded binary data object that represents the content of the file.
    /// </summary>
    [JsonPropertyName("fileContent")]
    public required string FileContent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
