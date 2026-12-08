using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class DeleteSecurityProfileError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidParameterException> _invalidParameterExceptionValue;

    private readonly Optional<ResourceInUseException> _resourceInUseExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private DeleteSecurityProfileError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidParameterException> invalidParameterExceptionValue,
        Optional<ResourceInUseException> resourceInUseExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidParameterExceptionValue = invalidParameterExceptionValue;
        _resourceInUseExceptionValue = resourceInUseExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static DeleteSecurityProfileError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static DeleteSecurityProfileError AsInternalServiceException(InternalServiceException value) =>
        new(default, Optional<InternalServiceException>.Some(value), default, default, default, default, default);

    private static DeleteSecurityProfileError AsInvalidParameterException(InvalidParameterException value) =>
        new(default, default, Optional<InvalidParameterException>.Some(value), default, default, default, default);

    private static DeleteSecurityProfileError AsResourceInUseException(ResourceInUseException value) =>
        new(default, default, default, Optional<ResourceInUseException>.Some(value), default, default, default);

    private static DeleteSecurityProfileError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static DeleteSecurityProfileError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static DeleteSecurityProfileError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value) =>
        _invalidParameterExceptionValue.TryGetValue(out value);

    public bool TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value) =>
        _resourceInUseExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidParameterException, TResult> onInvalidParameterException,
        Func<ResourceInUseException, TResult> onResourceInUseException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetInvalidParameterException(
                out var invalidParameterExceptionValue) => onInvalidParameterException(invalidParameterExceptionValue),
            _ when TryGetResourceInUseException(out var resourceInUseExceptionValue) => onResourceInUseException(
                resourceInUseExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteSecurityProfileError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<InternalServiceException> onInternalServiceException,
        Action<InvalidParameterException> onInvalidParameterException,
        Action<ResourceInUseException> onResourceInUseException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidParameterException(out var invalidParameterExceptionValue)) onInvalidParameterException(
            invalidParameterExceptionValue);
        else if (TryGetResourceInUseException(out var resourceInUseExceptionValue)) onResourceInUseException(
            resourceInUseExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteSecurityProfileError)} holds no value.");
    }

    private static Task<DeleteSecurityProfileError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidParameterException>().As(AsInvalidParameterException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ResourceInUseException>().As(AsResourceInUseException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteSecurityProfileError> Response { get; } = new(Create);
}
