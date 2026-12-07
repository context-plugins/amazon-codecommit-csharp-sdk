using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchDisassociateApprovalRuleTemplateFromRepositories>))]
public sealed class XAmzTargetBatchDisassociateApprovalRuleTemplateFromRepositories : OpenStringEnum<XAmzTargetBatchDisassociateApprovalRuleTemplateFromRepositories>
{
    private XAmzTargetBatchDisassociateApprovalRuleTemplateFromRepositories(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchDisassociateApprovalRuleTemplateFromRepositories CodeCommit20150413BatchDisassociateApprovalRuleTemplateFromRepositories = new(
        "CodeCommit_20150413.BatchDisassociateApprovalRuleTemplateFromRepositories");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413BatchDisassociateApprovalRuleTemplateFromRepositories,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413BatchDisassociateApprovalRuleTemplateFromRepositories => onCodeCommit20150413BatchDisassociateApprovalRuleTemplateFromRepositories(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413BatchDisassociateApprovalRuleTemplateFromRepositories,
        Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413BatchDisassociateApprovalRuleTemplateFromRepositories) onCodeCommit20150413BatchDisassociateApprovalRuleTemplateFromRepositories();
        else otherwise(Value);
    }
}
