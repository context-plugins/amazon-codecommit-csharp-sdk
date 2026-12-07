using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCodecommit.Core.ErrorResponse;
using AmazonCodecommit.Core.Models;

namespace AmazonCodecommit.Errors;

public sealed class UpdateRepositoryNameError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private UpdateRepositoryNameError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static UpdateRepositoryNameError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static UpdateRepositoryNameError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateRepositoryNameError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateRepositoryNameError)} holds no value.");
    }

    private static Task<UpdateRepositoryNameError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateRepositoryNameError> Response { get; } = new(Create);
}
