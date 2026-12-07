using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget CodeCommit20150413AssociateApprovalRuleTemplateWithRepository = new(
        "CodeCommit_20150413.AssociateApprovalRuleTemplateWithRepository");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413AssociateApprovalRuleTemplateWithRepository,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413AssociateApprovalRuleTemplateWithRepository => onCodeCommit20150413AssociateApprovalRuleTemplateWithRepository(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413AssociateApprovalRuleTemplateWithRepository, Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413AssociateApprovalRuleTemplateWithRepository) onCodeCommit20150413AssociateApprovalRuleTemplateWithRepository();
        else otherwise(Value);
    }
}
