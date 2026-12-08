using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class CreateHoursOfOperationError : ApiError
{
    private readonly Optional<DuplicateResourceException> _duplicateResourceExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidParameterException> _invalidParameterExceptionValue;

    private readonly Optional<LimitExceededException> _limitExceededExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceQuotaExceededException> _serviceQuotaExceededExceptionValue;

    private CreateHoursOfOperationError(Optional<DuplicateResourceException> duplicateResourceExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidParameterException> invalidParameterExceptionValue,
        Optional<LimitExceededException> limitExceededExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceQuotaExceededException> serviceQuotaExceededExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _duplicateResourceExceptionValue = duplicateResourceExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidParameterExceptionValue = invalidParameterExceptionValue;
        _limitExceededExceptionValue = limitExceededExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceQuotaExceededExceptionValue = serviceQuotaExceededExceptionValue;
    }

    private static CreateHoursOfOperationError AsDuplicateResourceException(DuplicateResourceException value) =>
        new(Optional<DuplicateResourceException>.Some(value), default, default, default, default, default, default);

    private static CreateHoursOfOperationError AsInternalServiceException(InternalServiceException value) =>
        new(default, Optional<InternalServiceException>.Some(value), default, default, default, default, default);

    private static CreateHoursOfOperationError AsInvalidParameterException(InvalidParameterException value) =>
        new(default, default, Optional<InvalidParameterException>.Some(value), default, default, default, default);

    private static CreateHoursOfOperationError AsLimitExceededException(LimitExceededException value) =>
        new(default, default, default, Optional<LimitExceededException>.Some(value), default, default, default);

    private static CreateHoursOfOperationError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static CreateHoursOfOperationError AsServiceQuotaExceededException(ServiceQuotaExceededException value) =>
        new(default, default, default, default, default, Optional<ServiceQuotaExceededException>.Some(value), default);

    private static CreateHoursOfOperationError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value) =>
        _duplicateResourceExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value) =>
        _invalidParameterExceptionValue.TryGetValue(out value);

    public bool TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value) =>
        _limitExceededExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value) =>
        _serviceQuotaExceededExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DuplicateResourceException, TResult> onDuplicateResourceException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidParameterException, TResult> onInvalidParameterException,
        Func<LimitExceededException, TResult> onLimitExceededException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceQuotaExceededException, TResult> onServiceQuotaExceededException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDuplicateResourceException(
                out var duplicateResourceExceptionValue) => onDuplicateResourceException(
                duplicateResourceExceptionValue),
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetInvalidParameterException(
                out var invalidParameterExceptionValue) => onInvalidParameterException(invalidParameterExceptionValue),
            _ when TryGetLimitExceededException(out var limitExceededExceptionValue) => onLimitExceededException(
                limitExceededExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceQuotaExceededException(
                out var serviceQuotaExceededExceptionValue) => onServiceQuotaExceededException(
                serviceQuotaExceededExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateHoursOfOperationError)} holds no value.")
        };

    public void Match(Action<DuplicateResourceException> onDuplicateResourceException,
        Action<InternalServiceException> onInternalServiceException,
        Action<InvalidParameterException> onInvalidParameterException,
        Action<LimitExceededException> onLimitExceededException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceQuotaExceededException> onServiceQuotaExceededException,
        Action<RawError> otherwise)
    {
        if (TryGetDuplicateResourceException(out var duplicateResourceExceptionValue)) onDuplicateResourceException(
            duplicateResourceExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidParameterException(out var invalidParameterExceptionValue)) onInvalidParameterException(
            invalidParameterExceptionValue);
        else if (TryGetLimitExceededException(out var limitExceededExceptionValue)) onLimitExceededException(
            limitExceededExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceQuotaExceededException(
            out var serviceQuotaExceededExceptionValue)) onServiceQuotaExceededException(
            serviceQuotaExceededExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateHoursOfOperationError)} holds no value.");
    }

    private static Task<CreateHoursOfOperationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidParameterException>().As(AsInvalidParameterException),
            402 => response.Json<ServiceQuotaExceededException>().As(AsServiceQuotaExceededException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<DuplicateResourceException>().As(AsDuplicateResourceException),
            429 => response.Json<LimitExceededException>().As(AsLimitExceededException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateHoursOfOperationError> Response { get; } = new(Create);
}
