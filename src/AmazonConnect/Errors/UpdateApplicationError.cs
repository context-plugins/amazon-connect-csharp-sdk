using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class UpdateApplicationError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<AppIntegrationsInvalidRequestException> _appIntegrationsInvalidRequestExceptionValue;

    private readonly Optional<AppIntegrationsResourceNotFoundException> _appIntegrationsResourceNotFoundExceptionValue;

    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<InternalServiceError> _internalServiceErrorValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private UpdateApplicationError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<AppIntegrationsInvalidRequestException> appIntegrationsInvalidRequestExceptionValue,
        Optional<AppIntegrationsResourceNotFoundException> appIntegrationsResourceNotFoundExceptionValue,
        Optional<ConflictException> conflictExceptionValue,
        Optional<InternalServiceError> internalServiceErrorValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _appIntegrationsInvalidRequestExceptionValue = appIntegrationsInvalidRequestExceptionValue;
        _appIntegrationsResourceNotFoundExceptionValue = appIntegrationsResourceNotFoundExceptionValue;
        _conflictExceptionValue = conflictExceptionValue;
        _internalServiceErrorValue = internalServiceErrorValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static UpdateApplicationError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static UpdateApplicationError AsAppIntegrationsInvalidRequestException(AppIntegrationsInvalidRequestException value) =>
        new(
            default,
            Optional<AppIntegrationsInvalidRequestException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static UpdateApplicationError AsAppIntegrationsResourceNotFoundException(AppIntegrationsResourceNotFoundException value) =>
        new(
            default,
            default,
            Optional<AppIntegrationsResourceNotFoundException>.Some(value),
            default,
            default,
            default,
            default);

    private static UpdateApplicationError AsConflictException(ConflictException value) =>
        new(default, default, default, Optional<ConflictException>.Some(value), default, default, default);

    private static UpdateApplicationError AsInternalServiceError(InternalServiceError value) =>
        new(default, default, default, default, Optional<InternalServiceError>.Some(value), default, default);

    private static UpdateApplicationError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static UpdateApplicationError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value) =>
        _appIntegrationsInvalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value) =>
        _appIntegrationsResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value) =>
        _internalServiceErrorValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<AppIntegrationsInvalidRequestException, TResult> onAppIntegrationsInvalidRequestException,
        Func<AppIntegrationsResourceNotFoundException, TResult> onAppIntegrationsResourceNotFoundException,
        Func<ConflictException, TResult> onConflictException,
        Func<InternalServiceError, TResult> onInternalServiceError,
        Func<ThrottlingException, TResult> onThrottlingException,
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
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetInternalServiceError(out var internalServiceErrorValue) => onInternalServiceError(
                internalServiceErrorValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateApplicationError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<AppIntegrationsInvalidRequestException> onAppIntegrationsInvalidRequestException,
        Action<AppIntegrationsResourceNotFoundException> onAppIntegrationsResourceNotFoundException,
        Action<ConflictException> onConflictException,
        Action<InternalServiceError> onInternalServiceError,
        Action<ThrottlingException> onThrottlingException,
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
        else if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetInternalServiceError(out var internalServiceErrorValue)) onInternalServiceError(
            internalServiceErrorValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateApplicationError)} holds no value.");
    }

    private static Task<UpdateApplicationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<AppIntegrationsInvalidRequestException>().As(AsAppIntegrationsInvalidRequestException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<AppIntegrationsResourceNotFoundException>().As(
                AsAppIntegrationsResourceNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServiceError>().As(AsInternalServiceError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateApplicationError> Response { get; } = new(Create);
}
