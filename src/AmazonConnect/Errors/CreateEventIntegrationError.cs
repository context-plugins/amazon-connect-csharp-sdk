using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class CreateEventIntegrationError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<AppIntegrationsInvalidRequestException> _appIntegrationsInvalidRequestExceptionValue;

    private readonly Optional<DuplicateResourceException> _duplicateResourceExceptionValue;

    private readonly Optional<InternalServiceError> _internalServiceErrorValue;

    private readonly Optional<ResourceQuotaExceededException> _resourceQuotaExceededExceptionValue;

    private CreateEventIntegrationError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<AppIntegrationsInvalidRequestException> appIntegrationsInvalidRequestExceptionValue,
        Optional<DuplicateResourceException> duplicateResourceExceptionValue,
        Optional<InternalServiceError> internalServiceErrorValue,
        Optional<ResourceQuotaExceededException> resourceQuotaExceededExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _appIntegrationsInvalidRequestExceptionValue = appIntegrationsInvalidRequestExceptionValue;
        _duplicateResourceExceptionValue = duplicateResourceExceptionValue;
        _internalServiceErrorValue = internalServiceErrorValue;
        _resourceQuotaExceededExceptionValue = resourceQuotaExceededExceptionValue;
    }

    private static CreateEventIntegrationError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default);

    private static CreateEventIntegrationError AsAppIntegrationsInvalidRequestException(AppIntegrationsInvalidRequestException value) =>
        new(default, Optional<AppIntegrationsInvalidRequestException>.Some(value), default, default, default, default);

    private static CreateEventIntegrationError AsDuplicateResourceException(DuplicateResourceException value) =>
        new(default, default, Optional<DuplicateResourceException>.Some(value), default, default, default);

    private static CreateEventIntegrationError AsInternalServiceError(InternalServiceError value) =>
        new(default, default, default, Optional<InternalServiceError>.Some(value), default, default);

    private static CreateEventIntegrationError AsResourceQuotaExceededException(ResourceQuotaExceededException value) =>
        new(default, default, default, default, Optional<ResourceQuotaExceededException>.Some(value), default);

    private static CreateEventIntegrationError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value) =>
        _appIntegrationsInvalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value) =>
        _duplicateResourceExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value) =>
        _internalServiceErrorValue.TryGetValue(out value);

    public bool TryGetResourceQuotaExceededException([NotNullWhen(true)] out ResourceQuotaExceededException? value) =>
        _resourceQuotaExceededExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<AppIntegrationsInvalidRequestException, TResult> onAppIntegrationsInvalidRequestException,
        Func<DuplicateResourceException, TResult> onDuplicateResourceException,
        Func<InternalServiceError, TResult> onInternalServiceError,
        Func<ResourceQuotaExceededException, TResult> onResourceQuotaExceededException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetAppIntegrationsInvalidRequestException(
                out var appIntegrationsInvalidRequestExceptionValue) => onAppIntegrationsInvalidRequestException(
                appIntegrationsInvalidRequestExceptionValue),
            _ when TryGetDuplicateResourceException(
                out var duplicateResourceExceptionValue) => onDuplicateResourceException(
                duplicateResourceExceptionValue),
            _ when TryGetInternalServiceError(out var internalServiceErrorValue) => onInternalServiceError(
                internalServiceErrorValue),
            _ when TryGetResourceQuotaExceededException(
                out var resourceQuotaExceededExceptionValue) => onResourceQuotaExceededException(
                resourceQuotaExceededExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateEventIntegrationError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<AppIntegrationsInvalidRequestException> onAppIntegrationsInvalidRequestException,
        Action<DuplicateResourceException> onDuplicateResourceException,
        Action<InternalServiceError> onInternalServiceError,
        Action<ResourceQuotaExceededException> onResourceQuotaExceededException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetAppIntegrationsInvalidRequestException(
            out var appIntegrationsInvalidRequestExceptionValue)) onAppIntegrationsInvalidRequestException(
            appIntegrationsInvalidRequestExceptionValue);
        else if (TryGetDuplicateResourceException(
            out var duplicateResourceExceptionValue)) onDuplicateResourceException(duplicateResourceExceptionValue);
        else if (TryGetInternalServiceError(out var internalServiceErrorValue)) onInternalServiceError(
            internalServiceErrorValue);
        else if (TryGetResourceQuotaExceededException(
            out var resourceQuotaExceededExceptionValue)) onResourceQuotaExceededException(
            resourceQuotaExceededExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateEventIntegrationError)} holds no value.");
    }

    private static Task<CreateEventIntegrationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<AppIntegrationsInvalidRequestException>().As(AsAppIntegrationsInvalidRequestException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            409 => response.Json<DuplicateResourceException>().As(AsDuplicateResourceException),
            429 => response.Json<ResourceQuotaExceededException>().As(AsResourceQuotaExceededException),
            500 => response.Json<InternalServiceError>().As(AsInternalServiceError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateEventIntegrationError> Response { get; } = new(Create);
}
