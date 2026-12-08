using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class ListRealtimeContactAnalysisSegmentsError : ApiError
{
    private readonly Optional<ContactLensAccessDeniedException> _contactLensAccessDeniedExceptionValue;

    private readonly Optional<ContactLensInternalServiceException> _contactLensInternalServiceExceptionValue;

    private readonly Optional<ContactLensInvalidRequestException> _contactLensInvalidRequestExceptionValue;

    private readonly Optional<ContactLensResourceNotFoundException> _contactLensResourceNotFoundExceptionValue;

    private readonly Optional<ContactLensThrottlingException> _contactLensThrottlingExceptionValue;

    private ListRealtimeContactAnalysisSegmentsError(Optional<ContactLensAccessDeniedException> contactLensAccessDeniedExceptionValue,
        Optional<ContactLensInternalServiceException> contactLensInternalServiceExceptionValue,
        Optional<ContactLensInvalidRequestException> contactLensInvalidRequestExceptionValue,
        Optional<ContactLensResourceNotFoundException> contactLensResourceNotFoundExceptionValue,
        Optional<ContactLensThrottlingException> contactLensThrottlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactLensAccessDeniedExceptionValue = contactLensAccessDeniedExceptionValue;
        _contactLensInternalServiceExceptionValue = contactLensInternalServiceExceptionValue;
        _contactLensInvalidRequestExceptionValue = contactLensInvalidRequestExceptionValue;
        _contactLensResourceNotFoundExceptionValue = contactLensResourceNotFoundExceptionValue;
        _contactLensThrottlingExceptionValue = contactLensThrottlingExceptionValue;
    }

    private static ListRealtimeContactAnalysisSegmentsError AsContactLensAccessDeniedException(ContactLensAccessDeniedException value) =>
        new(Optional<ContactLensAccessDeniedException>.Some(value), default, default, default, default, default);

    private static ListRealtimeContactAnalysisSegmentsError AsContactLensInternalServiceException(ContactLensInternalServiceException value) =>
        new(default, Optional<ContactLensInternalServiceException>.Some(value), default, default, default, default);

    private static ListRealtimeContactAnalysisSegmentsError AsContactLensInvalidRequestException(ContactLensInvalidRequestException value) =>
        new(default, default, Optional<ContactLensInvalidRequestException>.Some(value), default, default, default);

    private static ListRealtimeContactAnalysisSegmentsError AsContactLensResourceNotFoundException(ContactLensResourceNotFoundException value) =>
        new(default, default, default, Optional<ContactLensResourceNotFoundException>.Some(value), default, default);

    private static ListRealtimeContactAnalysisSegmentsError AsContactLensThrottlingException(ContactLensThrottlingException value) =>
        new(default, default, default, default, Optional<ContactLensThrottlingException>.Some(value), default);

    private static ListRealtimeContactAnalysisSegmentsError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetContactLensAccessDeniedException([NotNullWhen(true)] out ContactLensAccessDeniedException? value) =>
        _contactLensAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetContactLensInternalServiceException([NotNullWhen(true)] out ContactLensInternalServiceException? value) =>
        _contactLensInternalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetContactLensInvalidRequestException([NotNullWhen(true)] out ContactLensInvalidRequestException? value) =>
        _contactLensInvalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetContactLensResourceNotFoundException([NotNullWhen(true)] out ContactLensResourceNotFoundException? value) =>
        _contactLensResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetContactLensThrottlingException([NotNullWhen(true)] out ContactLensThrottlingException? value) =>
        _contactLensThrottlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactLensAccessDeniedException, TResult> onContactLensAccessDeniedException,
        Func<ContactLensInternalServiceException, TResult> onContactLensInternalServiceException,
        Func<ContactLensInvalidRequestException, TResult> onContactLensInvalidRequestException,
        Func<ContactLensResourceNotFoundException, TResult> onContactLensResourceNotFoundException,
        Func<ContactLensThrottlingException, TResult> onContactLensThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactLensAccessDeniedException(
                out var contactLensAccessDeniedExceptionValue) => onContactLensAccessDeniedException(
                contactLensAccessDeniedExceptionValue),
            _ when TryGetContactLensInternalServiceException(
                out var contactLensInternalServiceExceptionValue) => onContactLensInternalServiceException(
                contactLensInternalServiceExceptionValue),
            _ when TryGetContactLensInvalidRequestException(
                out var contactLensInvalidRequestExceptionValue) => onContactLensInvalidRequestException(
                contactLensInvalidRequestExceptionValue),
            _ when TryGetContactLensResourceNotFoundException(
                out var contactLensResourceNotFoundExceptionValue) => onContactLensResourceNotFoundException(
                contactLensResourceNotFoundExceptionValue),
            _ when TryGetContactLensThrottlingException(
                out var contactLensThrottlingExceptionValue) => onContactLensThrottlingException(
                contactLensThrottlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(ListRealtimeContactAnalysisSegmentsError)} holds no value.")
        };

    public void Match(Action<ContactLensAccessDeniedException> onContactLensAccessDeniedException,
        Action<ContactLensInternalServiceException> onContactLensInternalServiceException,
        Action<ContactLensInvalidRequestException> onContactLensInvalidRequestException,
        Action<ContactLensResourceNotFoundException> onContactLensResourceNotFoundException,
        Action<ContactLensThrottlingException> onContactLensThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetContactLensAccessDeniedException(
            out var contactLensAccessDeniedExceptionValue)) onContactLensAccessDeniedException(
            contactLensAccessDeniedExceptionValue);
        else if (TryGetContactLensInternalServiceException(
            out var contactLensInternalServiceExceptionValue)) onContactLensInternalServiceException(
            contactLensInternalServiceExceptionValue);
        else if (TryGetContactLensInvalidRequestException(
            out var contactLensInvalidRequestExceptionValue)) onContactLensInvalidRequestException(
            contactLensInvalidRequestExceptionValue);
        else if (TryGetContactLensResourceNotFoundException(
            out var contactLensResourceNotFoundExceptionValue)) onContactLensResourceNotFoundException(
            contactLensResourceNotFoundExceptionValue);
        else if (TryGetContactLensThrottlingException(
            out var contactLensThrottlingExceptionValue)) onContactLensThrottlingException(
            contactLensThrottlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListRealtimeContactAnalysisSegmentsError)} holds no value.");
    }

    private static Task<ListRealtimeContactAnalysisSegmentsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ContactLensInvalidRequestException>().As(AsContactLensInvalidRequestException),
            403 => response.Json<ContactLensAccessDeniedException>().As(AsContactLensAccessDeniedException),
            404 => response.Json<ContactLensResourceNotFoundException>().As(AsContactLensResourceNotFoundException),
            429 => response.Json<ContactLensThrottlingException>().As(AsContactLensThrottlingException),
            500 => response.Json<ContactLensInternalServiceException>().As(AsContactLensInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListRealtimeContactAnalysisSegmentsError> Response { get; } = new(Create);
}
