using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class CreateContactFlowModuleError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<DuplicateResourceException> _duplicateResourceExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidContactFlowModuleException> _invalidContactFlowModuleExceptionValue;

    private readonly Optional<LimitExceededException> _limitExceededExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private CreateContactFlowModuleError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<DuplicateResourceException> duplicateResourceExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidContactFlowModuleException> invalidContactFlowModuleExceptionValue,
        Optional<LimitExceededException> limitExceededExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _duplicateResourceExceptionValue = duplicateResourceExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidContactFlowModuleExceptionValue = invalidContactFlowModuleExceptionValue;
        _limitExceededExceptionValue = limitExceededExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
    }

    private static CreateContactFlowModuleError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static CreateContactFlowModuleError AsDuplicateResourceException(DuplicateResourceException value) =>
        new(default, Optional<DuplicateResourceException>.Some(value), default, default, default, default, default);

    private static CreateContactFlowModuleError AsInternalServiceException(InternalServiceException value) =>
        new(default, default, Optional<InternalServiceException>.Some(value), default, default, default, default);

    private static CreateContactFlowModuleError AsInvalidContactFlowModuleException(InvalidContactFlowModuleException value) =>
        new(
            default,
            default,
            default,
            Optional<InvalidContactFlowModuleException>.Some(value),
            default,
            default,
            default);

    private static CreateContactFlowModuleError AsLimitExceededException(LimitExceededException value) =>
        new(default, default, default, default, Optional<LimitExceededException>.Some(value), default, default);

    private static CreateContactFlowModuleError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, default, default, Optional<ResourceNotFoundException>.Some(value), default);

    private static CreateContactFlowModuleError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value) =>
        _duplicateResourceExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidContactFlowModuleException([NotNullWhen(true)] out InvalidContactFlowModuleException? value) =>
        _invalidContactFlowModuleExceptionValue.TryGetValue(out value);

    public bool TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value) =>
        _limitExceededExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<DuplicateResourceException, TResult> onDuplicateResourceException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidContactFlowModuleException, TResult> onInvalidContactFlowModuleException,
        Func<LimitExceededException, TResult> onLimitExceededException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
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
            _ when TryGetInvalidContactFlowModuleException(
                out var invalidContactFlowModuleExceptionValue) => onInvalidContactFlowModuleException(
                invalidContactFlowModuleExceptionValue),
            _ when TryGetLimitExceededException(out var limitExceededExceptionValue) => onLimitExceededException(
                limitExceededExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateContactFlowModuleError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<DuplicateResourceException> onDuplicateResourceException,
        Action<InternalServiceException> onInternalServiceException,
        Action<InvalidContactFlowModuleException> onInvalidContactFlowModuleException,
        Action<LimitExceededException> onLimitExceededException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetDuplicateResourceException(
            out var duplicateResourceExceptionValue)) onDuplicateResourceException(duplicateResourceExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidContactFlowModuleException(
            out var invalidContactFlowModuleExceptionValue)) onInvalidContactFlowModuleException(
            invalidContactFlowModuleExceptionValue);
        else if (TryGetLimitExceededException(out var limitExceededExceptionValue)) onLimitExceededException(
            limitExceededExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateContactFlowModuleError)} holds no value.");
    }

    private static Task<CreateContactFlowModuleError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidContactFlowModuleException>().As(AsInvalidContactFlowModuleException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<DuplicateResourceException>().As(AsDuplicateResourceException),
            429 => response.Json<LimitExceededException>().As(AsLimitExceededException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateContactFlowModuleError> Response { get; } = new(Create);
}
