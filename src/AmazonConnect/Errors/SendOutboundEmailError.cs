using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class SendOutboundEmailError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<IdempotencyException> _idempotencyExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidRequestException> _invalidRequestExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceQuotaExceededException> _serviceQuotaExceededExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private SendOutboundEmailError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<IdempotencyException> idempotencyExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidRequestException> invalidRequestExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceQuotaExceededException> serviceQuotaExceededExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _idempotencyExceptionValue = idempotencyExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidRequestExceptionValue = invalidRequestExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceQuotaExceededExceptionValue = serviceQuotaExceededExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static SendOutboundEmailError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default, default);

    private static SendOutboundEmailError AsIdempotencyException(IdempotencyException value) =>
        new(default, Optional<IdempotencyException>.Some(value), default, default, default, default, default, default);

    private static SendOutboundEmailError AsInternalServiceException(InternalServiceException value) =>
        new(
            default,
            default,
            Optional<InternalServiceException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static SendOutboundEmailError AsInvalidRequestException(InvalidRequestException value) =>
        new(
            default,
            default,
            default,
            Optional<InvalidRequestException>.Some(value),
            default,
            default,
            default,
            default);

    private static SendOutboundEmailError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<ResourceNotFoundException>.Some(value),
            default,
            default,
            default);

    private static SendOutboundEmailError AsServiceQuotaExceededException(ServiceQuotaExceededException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ServiceQuotaExceededException>.Some(value),
            default,
            default);

    private static SendOutboundEmailError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static SendOutboundEmailError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value) =>
        _idempotencyExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value) =>
        _invalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value) =>
        _serviceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<IdempotencyException, TResult> onIdempotencyException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidRequestException, TResult> onInvalidRequestException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceQuotaExceededException, TResult> onServiceQuotaExceededException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetIdempotencyException(out var idempotencyExceptionValue) => onIdempotencyException(
                idempotencyExceptionValue),
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetInvalidRequestException(out var invalidRequestExceptionValue) => onInvalidRequestException(
                invalidRequestExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceQuotaExceededException(
                out var serviceQuotaExceededExceptionValue) => onServiceQuotaExceededException(
                serviceQuotaExceededExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SendOutboundEmailError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<IdempotencyException> onIdempotencyException,
        Action<InternalServiceException> onInternalServiceException,
        Action<InvalidRequestException> onInvalidRequestException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceQuotaExceededException> onServiceQuotaExceededException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetIdempotencyException(out var idempotencyExceptionValue)) onIdempotencyException(
            idempotencyExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidRequestException(out var invalidRequestExceptionValue)) onInvalidRequestException(
            invalidRequestExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceQuotaExceededException(
            out var serviceQuotaExceededExceptionValue)) onServiceQuotaExceededException(
            serviceQuotaExceededExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SendOutboundEmailError)} holds no value.");
    }

    private static Task<SendOutboundEmailError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestException>().As(AsInvalidRequestException),
            402 => response.Json<ServiceQuotaExceededException>().As(AsServiceQuotaExceededException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<IdempotencyException>().As(AsIdempotencyException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SendOutboundEmailError> Response { get; } = new(Create);
}
