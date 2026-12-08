using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class CreateDataIntegrationAssociationError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<AppIntegrationsInvalidRequestException> _appIntegrationsInvalidRequestExceptionValue;

    private readonly Optional<AppIntegrationsResourceNotFoundException> _appIntegrationsResourceNotFoundExceptionValue;

    private readonly Optional<InternalServiceError> _internalServiceErrorValue;

    private readonly Optional<ResourceQuotaExceededException> _resourceQuotaExceededExceptionValue;

    private CreateDataIntegrationAssociationError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<AppIntegrationsInvalidRequestException> appIntegrationsInvalidRequestExceptionValue,
        Optional<AppIntegrationsResourceNotFoundException> appIntegrationsResourceNotFoundExceptionValue,
        Optional<InternalServiceError> internalServiceErrorValue,
        Optional<ResourceQuotaExceededException> resourceQuotaExceededExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _appIntegrationsInvalidRequestExceptionValue = appIntegrationsInvalidRequestExceptionValue;
        _appIntegrationsResourceNotFoundExceptionValue = appIntegrationsResourceNotFoundExceptionValue;
        _internalServiceErrorValue = internalServiceErrorValue;
        _resourceQuotaExceededExceptionValue = resourceQuotaExceededExceptionValue;
    }

    private static CreateDataIntegrationAssociationError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default);

    private static CreateDataIntegrationAssociationError AsAppIntegrationsInvalidRequestException(AppIntegrationsInvalidRequestException value) =>
        new(default, Optional<AppIntegrationsInvalidRequestException>.Some(value), default, default, default, default);

    private static CreateDataIntegrationAssociationError AsAppIntegrationsResourceNotFoundException(AppIntegrationsResourceNotFoundException value) =>
        new(
            default,
            default,
            Optional<AppIntegrationsResourceNotFoundException>.Some(value),
            default,
            default,
            default);

    private static CreateDataIntegrationAssociationError AsInternalServiceError(InternalServiceError value) =>
        new(default, default, default, Optional<InternalServiceError>.Some(value), default, default);

    private static CreateDataIntegrationAssociationError AsResourceQuotaExceededException(ResourceQuotaExceededException value) =>
        new(default, default, default, default, Optional<ResourceQuotaExceededException>.Some(value), default);

    private static CreateDataIntegrationAssociationError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value) =>
        _appIntegrationsInvalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value) =>
        _appIntegrationsResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value) =>
        _internalServiceErrorValue.TryGetValue(out value);

    public bool TryGetResourceQuotaExceededException([NotNullWhen(true)] out ResourceQuotaExceededException? value) =>
        _resourceQuotaExceededExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<AppIntegrationsInvalidRequestException, TResult> onAppIntegrationsInvalidRequestException,
        Func<AppIntegrationsResourceNotFoundException, TResult> onAppIntegrationsResourceNotFoundException,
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
            _ when TryGetAppIntegrationsResourceNotFoundException(
                out var appIntegrationsResourceNotFoundExceptionValue) => onAppIntegrationsResourceNotFoundException(
                appIntegrationsResourceNotFoundExceptionValue),
            _ when TryGetInternalServiceError(out var internalServiceErrorValue) => onInternalServiceError(
                internalServiceErrorValue),
            _ when TryGetResourceQuotaExceededException(
                out var resourceQuotaExceededExceptionValue) => onResourceQuotaExceededException(
                resourceQuotaExceededExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateDataIntegrationAssociationError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<AppIntegrationsInvalidRequestException> onAppIntegrationsInvalidRequestException,
        Action<AppIntegrationsResourceNotFoundException> onAppIntegrationsResourceNotFoundException,
        Action<InternalServiceError> onInternalServiceError,
        Action<ResourceQuotaExceededException> onResourceQuotaExceededException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetAppIntegrationsInvalidRequestException(
            out var appIntegrationsInvalidRequestExceptionValue)) onAppIntegrationsInvalidRequestException(
            appIntegrationsInvalidRequestExceptionValue);
        else if (TryGetAppIntegrationsResourceNotFoundException(
            out var appIntegrationsResourceNotFoundExceptionValue)) onAppIntegrationsResourceNotFoundException(
            appIntegrationsResourceNotFoundExceptionValue);
        else if (TryGetInternalServiceError(out var internalServiceErrorValue)) onInternalServiceError(
            internalServiceErrorValue);
        else if (TryGetResourceQuotaExceededException(
            out var resourceQuotaExceededExceptionValue)) onResourceQuotaExceededException(
            resourceQuotaExceededExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateDataIntegrationAssociationError)} holds no value.");
    }

    private static Task<CreateDataIntegrationAssociationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<AppIntegrationsInvalidRequestException>().As(AsAppIntegrationsInvalidRequestException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<AppIntegrationsResourceNotFoundException>().As(
                AsAppIntegrationsResourceNotFoundException),
            429 => response.Json<ResourceQuotaExceededException>().As(AsResourceQuotaExceededException),
            500 => response.Json<InternalServiceError>().As(AsInternalServiceError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateDataIntegrationAssociationError> Response { get; } = new(Create);
}
