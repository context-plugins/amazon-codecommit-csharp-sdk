using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAssociatedApprovalRuleTemplatesForRepository>))]
public sealed class XAmzTargetListAssociatedApprovalRuleTemplatesForRepository : OpenStringEnum<XAmzTargetListAssociatedApprovalRuleTemplatesForRepository>
{
    private XAmzTargetListAssociatedApprovalRuleTemplatesForRepository(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAssociatedApprovalRuleTemplatesForRepository CodeCommit20150413ListAssociatedApprovalRuleTemplatesForRepository = new(
        "CodeCommit_20150413.ListAssociatedApprovalRuleTemplatesForRepository");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413ListAssociatedApprovalRuleTemplatesForRepository,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413ListAssociatedApprovalRuleTemplatesForRepository => onCodeCommit20150413ListAssociatedApprovalRuleTemplatesForRepository(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413ListAssociatedApprovalRuleTemplatesForRepository,
        Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413ListAssociatedApprovalRuleTemplatesForRepository) onCodeCommit20150413ListAssociatedApprovalRuleTemplatesForRepository();
        else otherwise(Value);
    }
}
