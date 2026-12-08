using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class DescribeViewError : ApiError
{
    private readonly Optional<ParticipantConnectAccessDeniedException> _participantConnectAccessDeniedExceptionValue;

    private readonly Optional<ParticipantConnectInternalServerException> _participantConnectInternalServerExceptionValue;

    private readonly Optional<ParticipantConnectResourceNotFoundException> _participantConnectResourceNotFoundExceptionValue;

    private readonly Optional<ParticipantConnectThrottlingException> _participantConnectThrottlingExceptionValue;

    private readonly Optional<ParticipantConnectValidationException> _participantConnectValidationExceptionValue;

    private DescribeViewError(Optional<ParticipantConnectAccessDeniedException> participantConnectAccessDeniedExceptionValue,
        Optional<ParticipantConnectInternalServerException> participantConnectInternalServerExceptionValue,
        Optional<ParticipantConnectResourceNotFoundException> participantConnectResourceNotFoundExceptionValue,
        Optional<ParticipantConnectThrottlingException> participantConnectThrottlingExceptionValue,
        Optional<ParticipantConnectValidationException> participantConnectValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _participantConnectAccessDeniedExceptionValue = participantConnectAccessDeniedExceptionValue;
        _participantConnectInternalServerExceptionValue = participantConnectInternalServerExceptionValue;
        _participantConnectResourceNotFoundExceptionValue = participantConnectResourceNotFoundExceptionValue;
        _participantConnectThrottlingExceptionValue = participantConnectThrottlingExceptionValue;
        _participantConnectValidationExceptionValue = participantConnectValidationExceptionValue;
    }

    private static DescribeViewError AsParticipantConnectAccessDeniedException(ParticipantConnectAccessDeniedException value) =>
        new(Optional<ParticipantConnectAccessDeniedException>.Some(value), default, default, default, default, default);

    private static DescribeViewError AsParticipantConnectInternalServerException(ParticipantConnectInternalServerException value) =>
        new(
            default,
            Optional<ParticipantConnectInternalServerException>.Some(value),
            default,
            default,
            default,
            default);

    private static DescribeViewError AsParticipantConnectResourceNotFoundException(ParticipantConnectResourceNotFoundException value) =>
        new(
            default,
            default,
            Optional<ParticipantConnectResourceNotFoundException>.Some(value),
            default,
            default,
            default);

    private static DescribeViewError AsParticipantConnectThrottlingException(ParticipantConnectThrottlingException value) =>
        new(default, default, default, Optional<ParticipantConnectThrottlingException>.Some(value), default, default);

    private static DescribeViewError AsParticipantConnectValidationException(ParticipantConnectValidationException value) =>
        new(default, default, default, default, Optional<ParticipantConnectValidationException>.Some(value), default);

    private static DescribeViewError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetParticipantConnectAccessDeniedException([NotNullWhen(true)] out ParticipantConnectAccessDeniedException? value) =>
        _participantConnectAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetParticipantConnectInternalServerException([NotNullWhen(true)] out ParticipantConnectInternalServerException? value) =>
        _participantConnectInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetParticipantConnectResourceNotFoundException([NotNullWhen(true)] out ParticipantConnectResourceNotFoundException? value) =>
        _participantConnectResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetParticipantConnectThrottlingException([NotNullWhen(true)] out ParticipantConnectThrottlingException? value) =>
        _participantConnectThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetParticipantConnectValidationException([NotNullWhen(true)] out ParticipantConnectValidationException? value) =>
        _participantConnectValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ParticipantConnectAccessDeniedException, TResult> onParticipantConnectAccessDeniedException,
        Func<ParticipantConnectInternalServerException, TResult> onParticipantConnectInternalServerException,
        Func<ParticipantConnectResourceNotFoundException, TResult> onParticipantConnectResourceNotFoundException,
        Func<ParticipantConnectThrottlingException, TResult> onParticipantConnectThrottlingException,
        Func<ParticipantConnectValidationException, TResult> onParticipantConnectValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetParticipantConnectAccessDeniedException(
                out var participantConnectAccessDeniedExceptionValue) => onParticipantConnectAccessDeniedException(
                participantConnectAccessDeniedExceptionValue),
            _ when TryGetParticipantConnectInternalServerException(
                out var participantConnectInternalServerExceptionValue) => onParticipantConnectInternalServerException(
                participantConnectInternalServerExceptionValue),
            _ when TryGetParticipantConnectResourceNotFoundException(
                out var participantConnectResourceNotFoundExceptionValue) => onParticipantConnectResourceNotFoundException(
                participantConnectResourceNotFoundExceptionValue),
            _ when TryGetParticipantConnectThrottlingException(
                out var participantConnectThrottlingExceptionValue) => onParticipantConnectThrottlingException(
                participantConnectThrottlingExceptionValue),
            _ when TryGetParticipantConnectValidationException(
                out var participantConnectValidationExceptionValue) => onParticipantConnectValidationException(
                participantConnectValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DescribeViewError)} holds no value.")
        };

    public void Match(Action<ParticipantConnectAccessDeniedException> onParticipantConnectAccessDeniedException,
        Action<ParticipantConnectInternalServerException> onParticipantConnectInternalServerException,
        Action<ParticipantConnectResourceNotFoundException> onParticipantConnectResourceNotFoundException,
        Action<ParticipantConnectThrottlingException> onParticipantConnectThrottlingException,
        Action<ParticipantConnectValidationException> onParticipantConnectValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetParticipantConnectAccessDeniedException(
            out var participantConnectAccessDeniedExceptionValue)) onParticipantConnectAccessDeniedException(
            participantConnectAccessDeniedExceptionValue);
        else if (TryGetParticipantConnectInternalServerException(
            out var participantConnectInternalServerExceptionValue)) onParticipantConnectInternalServerException(
            participantConnectInternalServerExceptionValue);
        else if (TryGetParticipantConnectResourceNotFoundException(
            out var participantConnectResourceNotFoundExceptionValue)) onParticipantConnectResourceNotFoundException(
            participantConnectResourceNotFoundExceptionValue);
        else if (TryGetParticipantConnectThrottlingException(
            out var participantConnectThrottlingExceptionValue)) onParticipantConnectThrottlingException(
            participantConnectThrottlingExceptionValue);
        else if (TryGetParticipantConnectValidationException(
            out var participantConnectValidationExceptionValue)) onParticipantConnectValidationException(
            participantConnectValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DescribeViewError)} holds no value.");
    }

    private static Task<DescribeViewError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ParticipantConnectValidationException>().As(AsParticipantConnectValidationException),
            403 => response.Json<ParticipantConnectAccessDeniedException>().As(
                AsParticipantConnectAccessDeniedException),
            404 => response.Json<ParticipantConnectResourceNotFoundException>().As(
                AsParticipantConnectResourceNotFoundException),
            429 => response.Json<ParticipantConnectThrottlingException>().As(AsParticipantConnectThrottlingException),
            500 => response.Json<ParticipantConnectInternalServerException>().As(
                AsParticipantConnectInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeViewError> Response { get; } = new(Create);
}
