using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The extrapolated file mode permissions for the file. Valid values include EXECUTABLE and NORMAL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileModeFile>))]
public sealed class FileModeFile : OpenStringEnum<FileModeFile>
{
    private FileModeFile(string value) : base(value)
    {
    }

    public static readonly FileModeFile Executable = new("EXECUTABLE");

    public static readonly FileModeFile Normal = new("NORMAL");

    public static readonly FileModeFile Symlink = new("SYMLINK");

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
