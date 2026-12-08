using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class SendEventError : ApiError
{
    private readonly Optional<ParticipantConnectAccessDeniedException> _participantConnectAccessDeniedExceptionValue;

    private readonly Optional<ParticipantConnectConflictException> _participantConnectConflictExceptionValue;

    private readonly Optional<ParticipantConnectInternalServerException> _participantConnectInternalServerExceptionValue;

    private readonly Optional<ParticipantConnectThrottlingException> _participantConnectThrottlingExceptionValue;

    private readonly Optional<ParticipantConnectValidationException> _participantConnectValidationExceptionValue;

    private SendEventError(Optional<ParticipantConnectAccessDeniedException> participantConnectAccessDeniedExceptionValue,
        Optional<ParticipantConnectConflictException> participantConnectConflictExceptionValue,
        Optional<ParticipantConnectInternalServerException> participantConnectInternalServerExceptionValue,
        Optional<ParticipantConnectThrottlingException> participantConnectThrottlingExceptionValue,
        Optional<ParticipantConnectValidationException> participantConnectValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _participantConnectAccessDeniedExceptionValue = participantConnectAccessDeniedExceptionValue;
        _participantConnectConflictExceptionValue = participantConnectConflictExceptionValue;
        _participantConnectInternalServerExceptionValue = participantConnectInternalServerExceptionValue;
        _participantConnectThrottlingExceptionValue = participantConnectThrottlingExceptionValue;
        _participantConnectValidationExceptionValue = participantConnectValidationExceptionValue;
    }

    private static SendEventError AsParticipantConnectAccessDeniedException(ParticipantConnectAccessDeniedException value) =>
        new(Optional<ParticipantConnectAccessDeniedException>.Some(value), default, default, default, default, default);

    private static SendEventError AsParticipantConnectConflictException(ParticipantConnectConflictException value) =>
        new(default, Optional<ParticipantConnectConflictException>.Some(value), default, default, default, default);

    private static SendEventError AsParticipantConnectInternalServerException(ParticipantConnectInternalServerException value) =>
        new(
            default,
            default,
            Optional<ParticipantConnectInternalServerException>.Some(value),
            default,
            default,
            default);

    private static SendEventError AsParticipantConnectThrottlingException(ParticipantConnectThrottlingException value) =>
        new(default, default, default, Optional<ParticipantConnectThrottlingException>.Some(value), default, default);

    private static SendEventError AsParticipantConnectValidationException(ParticipantConnectValidationException value) =>
        new(default, default, default, default, Optional<ParticipantConnectValidationException>.Some(value), default);

    private static SendEventError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetParticipantConnectAccessDeniedException([NotNullWhen(true)] out ParticipantConnectAccessDeniedException? value) =>
        _participantConnectAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetParticipantConnectConflictException([NotNullWhen(true)] out ParticipantConnectConflictException? value) =>
        _participantConnectConflictExceptionValue.TryGetValue(out value);

    public bool TryGetParticipantConnectInternalServerException([NotNullWhen(true)] out ParticipantConnectInternalServerException? value) =>
        _participantConnectInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetParticipantConnectThrottlingException([NotNullWhen(true)] out ParticipantConnectThrottlingException? value) =>
        _participantConnectThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetParticipantConnectValidationException([NotNullWhen(true)] out ParticipantConnectValidationException? value) =>
        _participantConnectValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ParticipantConnectAccessDeniedException, TResult> onParticipantConnectAccessDeniedException,
        Func<ParticipantConnectConflictException, TResult> onParticipantConnectConflictException,
        Func<ParticipantConnectInternalServerException, TResult> onParticipantConnectInternalServerException,
        Func<ParticipantConnectThrottlingException, TResult> onParticipantConnectThrottlingException,
        Func<ParticipantConnectValidationException, TResult> onParticipantConnectValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetParticipantConnectAccessDeniedException(
                out var participantConnectAccessDeniedExceptionValue) => onParticipantConnectAccessDeniedException(
                participantConnectAccessDeniedExceptionValue),
            _ when TryGetParticipantConnectConflictException(
                out var participantConnectConflictExceptionValue) => onParticipantConnectConflictException(
                participantConnectConflictExceptionValue),
            _ when TryGetParticipantConnectInternalServerException(
                out var participantConnectInternalServerExceptionValue) => onParticipantConnectInternalServerException(
                participantConnectInternalServerExceptionValue),
            _ when TryGetParticipantConnectThrottlingException(
                out var participantConnectThrottlingExceptionValue) => onParticipantConnectThrottlingException(
                participantConnectThrottlingExceptionValue),
            _ when TryGetParticipantConnectValidationException(
                out var participantConnectValidationExceptionValue) => onParticipantConnectValidationException(
                participantConnectValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SendEventError)} holds no value.")
        };

    public void Match(Action<ParticipantConnectAccessDeniedException> onParticipantConnectAccessDeniedException,
        Action<ParticipantConnectConflictException> onParticipantConnectConflictException,
        Action<ParticipantConnectInternalServerException> onParticipantConnectInternalServerException,
        Action<ParticipantConnectThrottlingException> onParticipantConnectThrottlingException,
        Action<ParticipantConnectValidationException> onParticipantConnectValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetParticipantConnectAccessDeniedException(
            out var participantConnectAccessDeniedExceptionValue)) onParticipantConnectAccessDeniedException(
            participantConnectAccessDeniedExceptionValue);
        else if (TryGetParticipantConnectConflictException(
            out var participantConnectConflictExceptionValue)) onParticipantConnectConflictException(
            participantConnectConflictExceptionValue);
        else if (TryGetParticipantConnectInternalServerException(
            out var participantConnectInternalServerExceptionValue)) onParticipantConnectInternalServerException(
            participantConnectInternalServerExceptionValue);
        else if (TryGetParticipantConnectThrottlingException(
            out var participantConnectThrottlingExceptionValue)) onParticipantConnectThrottlingException(
            participantConnectThrottlingExceptionValue);
        else if (TryGetParticipantConnectValidationException(
            out var participantConnectValidationExceptionValue)) onParticipantConnectValidationException(
            participantConnectValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SendEventError)} holds no value.");
    }

    private static Task<SendEventError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ParticipantConnectValidationException>().As(AsParticipantConnectValidationException),
            403 => response.Json<ParticipantConnectAccessDeniedException>().As(
                AsParticipantConnectAccessDeniedException),
            409 => response.Json<ParticipantConnectConflictException>().As(AsParticipantConnectConflictException),
            429 => response.Json<ParticipantConnectThrottlingException>().As(AsParticipantConnectThrottlingException),
            500 => response.Json<ParticipantConnectInternalServerException>().As(
                AsParticipantConnectInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SendEventError> Response { get; } = new(Create);
}
