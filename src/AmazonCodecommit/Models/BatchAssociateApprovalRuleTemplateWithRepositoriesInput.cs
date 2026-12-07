using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record BatchAssociateApprovalRuleTemplateWithRepositoriesInput
{
    /// <summary>
    /// The name of the template you want to associate with one or more repositories.
    /// </summary>
    [JsonPropertyName("approvalRuleTemplateName")]
    public required string ApprovalRuleTemplateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The names of the repositories you want to associate with the template. The length constraint limit is for each string in the array. The array itself can be empty.
    /// </summary>
    [JsonPropertyName("repositoryNames")]
    public required IReadOnlyList<string> RepositoryNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchAssociateApprovalRuleTemplateWithRepositoriesInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApprovalRuleTemplateName.ValueEquals(other.ApprovalRuleTemplateName)
            && RepositoryNames.ValueEquals(other.RepositoryNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApprovalRuleTemplateName);
        hash.AddValue(RepositoryNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
