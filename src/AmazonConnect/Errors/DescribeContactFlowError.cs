using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class DescribeContactFlowError : ApiError
{
    private readonly Optional<ContactFlowNotPublishedException> _contactFlowNotPublishedExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidParameterException> _invalidParameterExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private DescribeContactFlowError(Optional<ContactFlowNotPublishedException> contactFlowNotPublishedExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidParameterException> invalidParameterExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactFlowNotPublishedExceptionValue = contactFlowNotPublishedExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidParameterExceptionValue = invalidParameterExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static DescribeContactFlowError AsContactFlowNotPublishedException(ContactFlowNotPublishedException value) =>
        new(Optional<ContactFlowNotPublishedException>.Some(value), default, default, default, default);

    private static DescribeContactFlowError AsInternalServiceException(InternalServiceException value) =>
        new(default, Optional<InternalServiceException>.Some(value), default, default, default);

    private static DescribeContactFlowError AsInvalidParameterException(InvalidParameterException value) =>
        new(default, default, Optional<InvalidParameterException>.Some(value), default, default);

    private static DescribeContactFlowError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static DescribeContactFlowError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetContactFlowNotPublishedException([NotNullWhen(true)] out ContactFlowNotPublishedException? value) =>
        _contactFlowNotPublishedExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value) =>
        _invalidParameterExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactFlowNotPublishedException, TResult> onContactFlowNotPublishedException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidParameterException, TResult> onInvalidParameterException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactFlowNotPublishedException(
                out var contactFlowNotPublishedExceptionValue) => onContactFlowNotPublishedException(
                contactFlowNotPublishedExceptionValue),
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetInvalidParameterException(
                out var invalidParameterExceptionValue) => onInvalidParameterException(invalidParameterExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DescribeContactFlowError)} holds no value.")
        };

    public void Match(Action<ContactFlowNotPublishedException> onContactFlowNotPublishedException,
        Action<InternalServiceException> onInternalServiceException,
        Action<InvalidParameterException> onInvalidParameterException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetContactFlowNotPublishedException(
            out var contactFlowNotPublishedExceptionValue)) onContactFlowNotPublishedException(
            contactFlowNotPublishedExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidParameterException(out var invalidParameterExceptionValue)) onInvalidParameterException(
            invalidParameterExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DescribeContactFlowError)} holds no value.");
    }

    private static Task<DescribeContactFlowError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidParameterException>().As(AsInvalidParameterException),
            404 => response.Json<ContactFlowNotPublishedException>().As(AsContactFlowNotPublishedException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeContactFlowError> Response { get; } = new(Create);
}
