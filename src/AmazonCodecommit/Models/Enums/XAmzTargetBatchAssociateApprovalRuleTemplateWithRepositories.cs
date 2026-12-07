using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchAssociateApprovalRuleTemplateWithRepositories>))]
public sealed class XAmzTargetBatchAssociateApprovalRuleTemplateWithRepositories : OpenStringEnum<XAmzTargetBatchAssociateApprovalRuleTemplateWithRepositories>
{
    private XAmzTargetBatchAssociateApprovalRuleTemplateWithRepositories(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchAssociateApprovalRuleTemplateWithRepositories CodeCommit20150413BatchAssociateApprovalRuleTemplateWithRepositories = new(
        "CodeCommit_20150413.BatchAssociateApprovalRuleTemplateWithRepositories");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413BatchAssociateApprovalRuleTemplateWithRepositories,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413BatchAssociateApprovalRuleTemplateWithRepositories => onCodeCommit20150413BatchAssociateApprovalRuleTemplateWithRepositories(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413BatchAssociateApprovalRuleTemplateWithRepositories,
        Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413BatchAssociateApprovalRuleTemplateWithRepositories) onCodeCommit20150413BatchAssociateApprovalRuleTemplateWithRepositories();
        else otherwise(Value);
    }
}
