using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class StopContactError : ApiError
{
    private readonly Optional<ContactNotFoundException> _contactNotFoundExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidActiveRegionException> _invalidActiveRegionExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private StopContactError(Optional<ContactNotFoundException> contactNotFoundExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidActiveRegionException> invalidActiveRegionExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactNotFoundExceptionValue = contactNotFoundExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidActiveRegionExceptionValue = invalidActiveRegionExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
    }

    private static StopContactError AsContactNotFoundException(ContactNotFoundException value) =>
        new(Optional<ContactNotFoundException>.Some(value), default, default, default, default);

    private static StopContactError AsInternalServiceException(InternalServiceException value) =>
        new(default, Optional<InternalServiceException>.Some(value), default, default, default);

    private static StopContactError AsInvalidActiveRegionException(InvalidActiveRegionException value) =>
        new(default, default, Optional<InvalidActiveRegionException>.Some(value), default, default);

    private static StopContactError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default);

    private static StopContactError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetContactNotFoundException([NotNullWhen(true)] out ContactNotFoundException? value) =>
        _contactNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidActiveRegionException([NotNullWhen(true)] out InvalidActiveRegionException? value) =>
        _invalidActiveRegionExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactNotFoundException, TResult> onContactNotFoundException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidActiveRegionException, TResult> onInvalidActiveRegionException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactNotFoundException(out var contactNotFoundExceptionValue) => onContactNotFoundException(
                contactNotFoundExceptionValue),
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetInvalidActiveRegionException(
                out var invalidActiveRegionExceptionValue) => onInvalidActiveRegionException(
                invalidActiveRegionExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(StopContactError)} holds no value.")
        };

    public void Match(Action<ContactNotFoundException> onContactNotFoundException,
        Action<InternalServiceException> onInternalServiceException,
        Action<InvalidActiveRegionException> onInvalidActiveRegionException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<RawError> otherwise)
    {
        if (TryGetContactNotFoundException(out var contactNotFoundExceptionValue)) onContactNotFoundException(
            contactNotFoundExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidActiveRegionException(
            out var invalidActiveRegionExceptionValue)) onInvalidActiveRegionException(
            invalidActiveRegionExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(StopContactError)} holds no value.");
    }

    private static Task<StopContactError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidActiveRegionException>().As(AsInvalidActiveRegionException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            410 => response.Json<ContactNotFoundException>().As(AsContactNotFoundException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<StopContactError> Response { get; } = new(Create);
}
