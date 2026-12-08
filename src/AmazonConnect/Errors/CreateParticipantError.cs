using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class CreateParticipantError : ApiError
{
    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidRequestException> _invalidRequestExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceQuotaExceededException> _serviceQuotaExceededExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private CreateParticipantError(Optional<ConflictException> conflictExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidRequestException> invalidRequestExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceQuotaExceededException> serviceQuotaExceededExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _conflictExceptionValue = conflictExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidRequestExceptionValue = invalidRequestExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceQuotaExceededExceptionValue = serviceQuotaExceededExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static CreateParticipantError AsConflictException(ConflictException value) =>
        new(Optional<ConflictException>.Some(value), default, default, default, default, default, default);

    private static CreateParticipantError AsInternalServiceException(InternalServiceException value) =>
        new(default, Optional<InternalServiceException>.Some(value), default, default, default, default, default);

    private static CreateParticipantError AsInvalidRequestException(InvalidRequestException value) =>
        new(default, default, Optional<InvalidRequestException>.Some(value), default, default, default, default);

    private static CreateParticipantError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default, default);

    private static CreateParticipantError AsServiceQuotaExceededException(ServiceQuotaExceededException value) =>
        new(default, default, default, default, Optional<ServiceQuotaExceededException>.Some(value), default, default);

    private static CreateParticipantError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static CreateParticipantError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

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

    public TResult Match<TResult>(Func<ConflictException, TResult> onConflictException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidRequestException, TResult> onInvalidRequestException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceQuotaExceededException, TResult> onServiceQuotaExceededException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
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
            _ => throw new InvalidOperationException($"{nameof(CreateParticipantError)} holds no value.")
        };

    public void Match(Action<ConflictException> onConflictException,
        Action<InternalServiceException> onInternalServiceException,
        Action<InvalidRequestException> onInvalidRequestException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceQuotaExceededException> onServiceQuotaExceededException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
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
        else throw new InvalidOperationException($"{nameof(CreateParticipantError)} holds no value.");
    }

    private static Task<CreateParticipantError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestException>().As(AsInvalidRequestException),
            402 => response.Json<ServiceQuotaExceededException>().As(AsServiceQuotaExceededException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateParticipantError> Response { get; } = new(Create);
}
