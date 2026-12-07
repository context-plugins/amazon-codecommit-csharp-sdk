using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// The type of the object in the destination branch.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationObjectTypes>))]
public sealed class DestinationObjectTypes : OpenStringEnum<DestinationObjectTypes>
{
    private DestinationObjectTypes(string value) : base(value)
    {
    }

    public static readonly DestinationObjectTypes File = new("FILE");

    public static readonly DestinationObjectTypes Directory = new("DIRECTORY");

    public static readonly DestinationObjectTypes GitLink = new("GIT_LINK");

    public static readonly DestinationObjectTypes SymbolicLink = new("SYMBOLIC_LINK");

    public TResult Match<TResult>(Func<TResult> onFile,
        Func<TResult> onDirectory,
        Func<TResult> onGitLink,
        Func<TResult> onSymbolicLink,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == File => onFile(),
            _ when this == Directory => onDirectory(),
            _ when this == GitLink => onGitLink(),
            _ when this == SymbolicLink => onSymbolicLink(),
            _ => otherwise(Value)
        };

    public void Match(Action onFile,
        Action onDirectory,
        Action onGitLink,
        Action onSymbolicLink,
        Action<string> otherwise)
    {
        if (this == File) onFile();
        else if (this == Directory) onDirectory();
        else if (this == GitLink) onGitLink();
        else if (this == SymbolicLink) onSymbolicLink();
        else otherwise(Value);
    }
}
