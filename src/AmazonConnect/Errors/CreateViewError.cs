using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class CreateViewError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<DuplicateResourceException> _duplicateResourceExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidParameterException> _invalidParameterExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceQuotaExceededException> _serviceQuotaExceededExceptionValue;

    private readonly Optional<TooManyRequestsException> _tooManyRequestsExceptionValue;

    private CreateViewError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<DuplicateResourceException> duplicateResourceExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidParameterException> invalidParameterExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceQuotaExceededException> serviceQuotaExceededExceptionValue,
        Optional<TooManyRequestsException> tooManyRequestsExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _duplicateResourceExceptionValue = duplicateResourceExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidParameterExceptionValue = invalidParameterExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceQuotaExceededExceptionValue = serviceQuotaExceededExceptionValue;
        _tooManyRequestsExceptionValue = tooManyRequestsExceptionValue;
    }

    private static CreateViewError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default, default);

    private static CreateViewError AsDuplicateResourceException(DuplicateResourceException value) =>
        new(
            default,
            Optional<DuplicateResourceException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static CreateViewError AsInternalServiceException(InternalServiceException value) =>
        new(
            default,
            default,
            Optional<InternalServiceException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static CreateViewError AsInvalidParameterException(InvalidParameterException value) =>
        new(
            default,
            default,
            default,
            Optional<InvalidParameterException>.Some(value),
            default,
            default,
            default,
            default);

    private static CreateViewError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<ResourceNotFoundException>.Some(value),
            default,
            default,
            default);

    private static CreateViewError AsServiceQuotaExceededException(ServiceQuotaExceededException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ServiceQuotaExceededException>.Some(value),
            default,
            default);

    private static CreateViewError AsTooManyRequestsException(TooManyRequestsException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<TooManyRequestsException>.Some(value),
            default);

    private static CreateViewError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value) =>
        _duplicateResourceExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value) =>
        _invalidParameterExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value) =>
        _serviceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value) =>
        _tooManyRequestsExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<DuplicateResourceException, TResult> onDuplicateResourceException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidParameterException, TResult> onInvalidParameterException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceQuotaExceededException, TResult> onServiceQuotaExceededException,
        Func<TooManyRequestsException, TResult> onTooManyRequestsException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetDuplicateResourceException(
                out var duplicateResourceExceptionValue) => onDuplicateResourceException(
                duplicateResourceExceptionValue),
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetInvalidParameterException(
                out var invalidParameterExceptionValue) => onInvalidParameterException(invalidParameterExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceQuotaExceededException(
                out var serviceQuotaExceededExceptionValue) => onServiceQuotaExceededException(
                serviceQuotaExceededExceptionValue),
            _ when TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue) => onTooManyRequestsException(
                tooManyRequestsExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateViewError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<DuplicateResourceException> onDuplicateResourceException,
        Action<InternalServiceException> onInternalServiceException,
        Action<InvalidParameterException> onInvalidParameterException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceQuotaExceededException> onServiceQuotaExceededException,
        Action<TooManyRequestsException> onTooManyRequestsException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetDuplicateResourceException(
            out var duplicateResourceExceptionValue)) onDuplicateResourceException(duplicateResourceExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidParameterException(out var invalidParameterExceptionValue)) onInvalidParameterException(
            invalidParameterExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceQuotaExceededException(
            out var serviceQuotaExceededExceptionValue)) onServiceQuotaExceededException(
            serviceQuotaExceededExceptionValue);
        else if (TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue)) onTooManyRequestsException(
            tooManyRequestsExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateViewError)} holds no value.");
    }

    private static Task<CreateViewError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidParameterException>().As(AsInvalidParameterException),
            402 => response.Json<ServiceQuotaExceededException>().As(AsServiceQuotaExceededException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<DuplicateResourceException>().As(AsDuplicateResourceException),
            429 => response.Json<TooManyRequestsException>().As(AsTooManyRequestsException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateViewError> Response { get; } = new(Create);
}
