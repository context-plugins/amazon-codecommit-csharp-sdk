using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Extensions;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Models;

public record BatchDisassociateApprovalRuleTemplateFromRepositoriesOutput
{
    /// <summary>
    /// A list of repository names that have had their association with the template removed.
    /// </summary>
    [JsonPropertyName("disassociatedRepositoryNames")]
    public required IReadOnlyList<string> DisassociatedRepositoryNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of any errors that might have occurred while attempting to remove the association between the template and the repositories.
    /// </summary>
    [JsonPropertyName("errors")]
    public required IReadOnlyList<BatchDisassociateApprovalRuleTemplateFromRepositoriesError> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDisassociateApprovalRuleTemplateFromRepositoriesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DisassociatedRepositoryNames.ValueEquals(other.DisassociatedRepositoryNames)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DisassociatedRepositoryNames);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
