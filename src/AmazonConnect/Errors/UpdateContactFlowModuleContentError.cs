using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class UpdateContactFlowModuleContentError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidContactFlowModuleException> _invalidContactFlowModuleExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private UpdateContactFlowModuleContentError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidContactFlowModuleException> invalidContactFlowModuleExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidContactFlowModuleExceptionValue = invalidContactFlowModuleExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static UpdateContactFlowModuleContentError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default);

    private static UpdateContactFlowModuleContentError AsInternalServiceException(InternalServiceException value) =>
        new(default, Optional<InternalServiceException>.Some(value), default, default, default, default);

    private static UpdateContactFlowModuleContentError AsInvalidContactFlowModuleException(InvalidContactFlowModuleException value) =>
        new(default, default, Optional<InvalidContactFlowModuleException>.Some(value), default, default, default);

    private static UpdateContactFlowModuleContentError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static UpdateContactFlowModuleContentError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static UpdateContactFlowModuleContentError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidContactFlowModuleException([NotNullWhen(true)] out InvalidContactFlowModuleException? value) =>
        _invalidContactFlowModuleExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidContactFlowModuleException, TResult> onInvalidContactFlowModuleException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetInvalidContactFlowModuleException(
                out var invalidContactFlowModuleExceptionValue) => onInvalidContactFlowModuleException(
                invalidContactFlowModuleExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateContactFlowModuleContentError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<InternalServiceException> onInternalServiceException,
        Action<InvalidContactFlowModuleException> onInvalidContactFlowModuleException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidContactFlowModuleException(
            out var invalidContactFlowModuleExceptionValue)) onInvalidContactFlowModuleException(
            invalidContactFlowModuleExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateContactFlowModuleContentError)} holds no value.");
    }

    private static Task<UpdateContactFlowModuleContentError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidContactFlowModuleException>().As(AsInvalidContactFlowModuleException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateContactFlowModuleContentError> Response { get; } = new(Create);
}
