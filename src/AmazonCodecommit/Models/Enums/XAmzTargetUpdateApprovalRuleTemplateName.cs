using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateApprovalRuleTemplateName>))]
public sealed class XAmzTargetUpdateApprovalRuleTemplateName : OpenStringEnum<XAmzTargetUpdateApprovalRuleTemplateName>
{
    private XAmzTargetUpdateApprovalRuleTemplateName(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateApprovalRuleTemplateName CodeCommit20150413UpdateApprovalRuleTemplateName = new(
        "CodeCommit_20150413.UpdateApprovalRuleTemplateName");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413UpdateApprovalRuleTemplateName,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413UpdateApprovalRuleTemplateName => onCodeCommit20150413UpdateApprovalRuleTemplateName(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413UpdateApprovalRuleTemplateName, Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413UpdateApprovalRuleTemplateName) onCodeCommit20150413UpdateApprovalRuleTemplateName();
        else otherwise(Value);
    }
}
