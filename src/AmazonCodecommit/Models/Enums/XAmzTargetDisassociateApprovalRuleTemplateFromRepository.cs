using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociateApprovalRuleTemplateFromRepository>))]
public sealed class XAmzTargetDisassociateApprovalRuleTemplateFromRepository : OpenStringEnum<XAmzTargetDisassociateApprovalRuleTemplateFromRepository>
{
    private XAmzTargetDisassociateApprovalRuleTemplateFromRepository(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociateApprovalRuleTemplateFromRepository CodeCommit20150413DisassociateApprovalRuleTemplateFromRepository = new(
        "CodeCommit_20150413.DisassociateApprovalRuleTemplateFromRepository");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413DisassociateApprovalRuleTemplateFromRepository,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413DisassociateApprovalRuleTemplateFromRepository => onCodeCommit20150413DisassociateApprovalRuleTemplateFromRepository(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413DisassociateApprovalRuleTemplateFromRepository,
        Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413DisassociateApprovalRuleTemplateFromRepository) onCodeCommit20150413DisassociateApprovalRuleTemplateFromRepository();
        else otherwise(Value);
    }
}
