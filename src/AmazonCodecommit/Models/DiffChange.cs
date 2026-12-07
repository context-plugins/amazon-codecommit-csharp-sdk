using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Models;
using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Models;

public record DiffChange
{
    /// <summary>
    /// The type of change for this line. Possible values: CONTEXT – Unchanged line included for surrounding context. ADD – Line added in the after blob. DELETE – Line removed from the before blob.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeEnum? Type { get; init; }

    /// <summary>
    /// The 1-based line number in the before blob. This field is omitted for ADD lines.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("beforeLineNumber")]
    public int? BeforeLineNumber { get; init; }

    /// <summary>
    /// The 1-based line number in the after blob. This field is omitted for DELETE lines.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("afterLineNumber")]
    public int? AfterLineNumber { get; init; }

    /// <summary>
    /// The text content of the line, without the trailing newline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public string? Content { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
