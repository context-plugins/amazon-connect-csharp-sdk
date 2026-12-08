using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class UpdateContactFlowContentError : ApiError
{
    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidContactFlowException> _invalidContactFlowExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private UpdateContactFlowContentError(Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidContactFlowException> invalidContactFlowExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidContactFlowExceptionValue = invalidContactFlowExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static UpdateContactFlowContentError AsInternalServiceException(InternalServiceException value) =>
        new(Optional<InternalServiceException>.Some(value), default, default, default, default);

    private static UpdateContactFlowContentError AsInvalidContactFlowException(InvalidContactFlowException value) =>
        new(default, Optional<InvalidContactFlowException>.Some(value), default, default, default);

    private static UpdateContactFlowContentError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static UpdateContactFlowContentError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static UpdateContactFlowContentError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidContactFlowException([NotNullWhen(true)] out InvalidContactFlowException? value) =>
        _invalidContactFlowExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidContactFlowException, TResult> onInvalidContactFlowException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetInvalidContactFlowException(
                out var invalidContactFlowExceptionValue) => onInvalidContactFlowException(
                invalidContactFlowExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateContactFlowContentError)} holds no value.")
        };

    public void Match(Action<InternalServiceException> onInternalServiceException,
        Action<InvalidContactFlowException> onInvalidContactFlowException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidContactFlowException(
            out var invalidContactFlowExceptionValue)) onInvalidContactFlowException(invalidContactFlowExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateContactFlowContentError)} holds no value.");
    }

    private static Task<UpdateContactFlowContentError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidContactFlowException>().As(AsInvalidContactFlowException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateContactFlowContentError> Response { get; } = new(Create);
}
