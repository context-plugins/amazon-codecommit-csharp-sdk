using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record BeforeCommitIdAndAfterCommitIdAreSameExceptionError
{
    /// <summary>
    /// Any message associated with the exception.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
