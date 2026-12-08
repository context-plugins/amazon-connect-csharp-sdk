using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class UpdateContactRoutingDataError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidActiveRegionException> _invalidActiveRegionExceptionValue;

    private readonly Optional<ResourceConflictException> _resourceConflictExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private UpdateContactRoutingDataError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidActiveRegionException> invalidActiveRegionExceptionValue,
        Optional<ResourceConflictException> resourceConflictExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidActiveRegionExceptionValue = invalidActiveRegionExceptionValue;
        _resourceConflictExceptionValue = resourceConflictExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static UpdateContactRoutingDataError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static UpdateContactRoutingDataError AsInternalServiceException(InternalServiceException value) =>
        new(default, Optional<InternalServiceException>.Some(value), default, default, default, default, default);

    private static UpdateContactRoutingDataError AsInvalidActiveRegionException(InvalidActiveRegionException value) =>
        new(default, default, Optional<InvalidActiveRegionException>.Some(value), default, default, default, default);

    private static UpdateContactRoutingDataError AsResourceConflictException(ResourceConflictException value) =>
        new(default, default, default, Optional<ResourceConflictException>.Some(value), default, default, default);

    private static UpdateContactRoutingDataError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static UpdateContactRoutingDataError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static UpdateContactRoutingDataError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidActiveRegionException([NotNullWhen(true)] out InvalidActiveRegionException? value) =>
        _invalidActiveRegionExceptionValue.TryGetValue(out value);

    public bool TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value) =>
        _resourceConflictExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidActiveRegionException, TResult> onInvalidActiveRegionException,
        Func<ResourceConflictException, TResult> onResourceConflictException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetInvalidActiveRegionException(
                out var invalidActiveRegionExceptionValue) => onInvalidActiveRegionException(
                invalidActiveRegionExceptionValue),
            _ when TryGetResourceConflictException(
                out var resourceConflictExceptionValue) => onResourceConflictException(resourceConflictExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateContactRoutingDataError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<InternalServiceException> onInternalServiceException,
        Action<InvalidActiveRegionException> onInvalidActiveRegionException,
        Action<ResourceConflictException> onResourceConflictException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidActiveRegionException(
            out var invalidActiveRegionExceptionValue)) onInvalidActiveRegionException(
            invalidActiveRegionExceptionValue);
        else if (TryGetResourceConflictException(out var resourceConflictExceptionValue)) onResourceConflictException(
            resourceConflictExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateContactRoutingDataError)} holds no value.");
    }

    private static Task<UpdateContactRoutingDataError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidActiveRegionException>().As(AsInvalidActiveRegionException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ResourceConflictException>().As(AsResourceConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateContactRoutingDataError> Response { get; } = new(Create);
}
