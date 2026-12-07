using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record BatchAssociateApprovalRuleTemplateWithRepositoriesOutput
{
    /// <summary>
    /// A list of names of the repositories that have been associated with the template.
    /// </summary>
    [JsonPropertyName("associatedRepositoryNames")]
    public required IReadOnlyList<string> AssociatedRepositoryNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of any errors that might have occurred while attempting to create the association between the template and the repositories.
    /// </summary>
    [JsonPropertyName("errors")]
    public required IReadOnlyList<BatchAssociateApprovalRuleTemplateWithRepositoriesError> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchAssociateApprovalRuleTemplateWithRepositoriesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssociatedRepositoryNames.ValueEquals(other.AssociatedRepositoryNames)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssociatedRepositoryNames);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
