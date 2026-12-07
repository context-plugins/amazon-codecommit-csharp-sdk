using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The file mode to apply during conflict resoltion.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileModeAwsCodeCommitOperationsApi>))]
public sealed class FileModeAwsCodeCommitOperationsApi : OpenStringEnum<FileModeAwsCodeCommitOperationsApi>
{
    private FileModeAwsCodeCommitOperationsApi(string value) : base(value)
    {
    }

    public static readonly FileModeAwsCodeCommitOperationsApi Executable = new("EXECUTABLE");

    public static readonly FileModeAwsCodeCommitOperationsApi Normal = new("NORMAL");

    public static readonly FileModeAwsCodeCommitOperationsApi Symlink = new("SYMLINK");

    public TResult Match<TResult>(Func<TResult> onExecutable,
        Func<TResult> onNormal,
        Func<TResult> onSymlink,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Executable => onExecutable(),
            _ when this == Normal => onNormal(),
            _ when this == Symlink => onSymlink(),
            _ => otherwise(Value)
        };

    public void Match(Action onExecutable, Action onNormal, Action onSymlink, Action<string> otherwise)
    {
        if (this == Executable) onExecutable();
        else if (this == Normal) onNormal();
        else if (this == Symlink) onSymlink();
        else otherwise(Value);
    }
}
