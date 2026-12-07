using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRepositoriesForApprovalRuleTemplate>))]
public sealed class XAmzTargetListRepositoriesForApprovalRuleTemplate : OpenStringEnum<XAmzTargetListRepositoriesForApprovalRuleTemplate>
{
    private XAmzTargetListRepositoriesForApprovalRuleTemplate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRepositoriesForApprovalRuleTemplate CodeCommit20150413ListRepositoriesForApprovalRuleTemplate = new(
        "CodeCommit_20150413.ListRepositoriesForApprovalRuleTemplate");

    public TResult Match<TResult>(Func<TResult> onCodeCommit20150413ListRepositoriesForApprovalRuleTemplate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeCommit20150413ListRepositoriesForApprovalRuleTemplate => onCodeCommit20150413ListRepositoriesForApprovalRuleTemplate(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeCommit20150413ListRepositoriesForApprovalRuleTemplate, Action<string> otherwise)
    {
        if (this ==
            CodeCommit20150413ListRepositoriesForApprovalRuleTemplate) onCodeCommit20150413ListRepositoriesForApprovalRuleTemplate();
        else otherwise(Value);
    }
}
