using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class UntagContactError : ApiError
{
    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidActiveRegionException> _invalidActiveRegionExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private UntagContactError(Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidActiveRegionException> invalidActiveRegionExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidActiveRegionExceptionValue = invalidActiveRegionExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static UntagContactError AsInternalServiceException(InternalServiceException value) =>
        new(Optional<InternalServiceException>.Some(value), default, default, default, default);

    private static UntagContactError AsInvalidActiveRegionException(InvalidActiveRegionException value) =>
        new(default, Optional<InvalidActiveRegionException>.Some(value), default, default, default);

    private static UntagContactError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static UntagContactError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static UntagContactError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidActiveRegionException([NotNullWhen(true)] out InvalidActiveRegionException? value) =>
        _invalidActiveRegionExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidActiveRegionException, TResult> onInvalidActiveRegionException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetInvalidActiveRegionException(
                out var invalidActiveRegionExceptionValue) => onInvalidActiveRegionException(
                invalidActiveRegionExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UntagContactError)} holds no value.")
        };

    public void Match(Action<InternalServiceException> onInternalServiceException,
        Action<InvalidActiveRegionException> onInvalidActiveRegionException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidActiveRegionException(
            out var invalidActiveRegionExceptionValue)) onInvalidActiveRegionException(
            invalidActiveRegionExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UntagContactError)} holds no value.");
    }

    private static Task<UntagContactError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidActiveRegionException>().As(AsInvalidActiveRegionException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UntagContactError> Response { get; } = new(Create);
}
