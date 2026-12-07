using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The extrapolated file mode permissions of the blob. Valid values include strings such as EXECUTABLE and not numeric values. The file mode permissions returned by this API are not the standard file mode permission values, such as 100644, but rather extrapolated values. See the supported return values.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileModeAwsCodeCommitFileApi>))]
public sealed class FileModeAwsCodeCommitFileApi : OpenStringEnum<FileModeAwsCodeCommitFileApi>
{
    private FileModeAwsCodeCommitFileApi(string value) : base(value)
    {
    }

    public static readonly FileModeAwsCodeCommitFileApi Executable = new("EXECUTABLE");

    public static readonly FileModeAwsCodeCommitFileApi Normal = new("NORMAL");

    public static readonly FileModeAwsCodeCommitFileApi Symlink = new("SYMLINK");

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
