using System;
using System.Text.Json.Serialization;
using AmazonCodecommit.Core.Enum;

namespace AmazonCodecommit.Models.Enums;

/// <summary>
/// An error code that specifies the type of failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode EncryptionIntegrityChecksFailedException = new(
        "EncryptionIntegrityChecksFailedException");

    public static readonly ErrorCode EncryptionKeyAccessDeniedException = new("EncryptionKeyAccessDeniedException");

    public static readonly ErrorCode EncryptionKeyDisabledException = new("EncryptionKeyDisabledException");

    public static readonly ErrorCode EncryptionKeyNotFoundException = new("EncryptionKeyNotFoundException");

    public static readonly ErrorCode EncryptionKeyUnavailableException = new("EncryptionKeyUnavailableException");

    public static readonly ErrorCode RepositoryDoesNotExistException = new("RepositoryDoesNotExistException");

    public TResult Match<TResult>(Func<TResult> onEncryptionIntegrityChecksFailedException,
        Func<TResult> onEncryptionKeyAccessDeniedException,
        Func<TResult> onEncryptionKeyDisabledException,
        Func<TResult> onEncryptionKeyNotFoundException,
        Func<TResult> onEncryptionKeyUnavailableException,
        Func<TResult> onRepositoryDoesNotExistException,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EncryptionIntegrityChecksFailedException => onEncryptionIntegrityChecksFailedException(),
            _ when this == EncryptionKeyAccessDeniedException => onEncryptionKeyAccessDeniedException(),
            _ when this == EncryptionKeyDisabledException => onEncryptionKeyDisabledException(),
            _ when this == EncryptionKeyNotFoundException => onEncryptionKeyNotFoundException(),
            _ when this == EncryptionKeyUnavailableException => onEncryptionKeyUnavailableException(),
            _ when this == RepositoryDoesNotExistException => onRepositoryDoesNotExistException(),
            _ => otherwise(Value)
        };

    public void Match(Action onEncryptionIntegrityChecksFailedException,
        Action onEncryptionKeyAccessDeniedException,
        Action onEncryptionKeyDisabledException,
        Action onEncryptionKeyNotFoundException,
        Action onEncryptionKeyUnavailableException,
        Action onRepositoryDoesNotExistException,
        Action<string> otherwise)
    {
        if (this == EncryptionIntegrityChecksFailedException) onEncryptionIntegrityChecksFailedException();
        else if (this == EncryptionKeyAccessDeniedException) onEncryptionKeyAccessDeniedException();
        else if (this == EncryptionKeyDisabledException) onEncryptionKeyDisabledException();
        else if (this == EncryptionKeyNotFoundException) onEncryptionKeyNotFoundException();
        else if (this == EncryptionKeyUnavailableException) onEncryptionKeyUnavailableException();
        else if (this == RepositoryDoesNotExistException) onRepositoryDoesNotExistException();
        else otherwise(Value);
    }
}
