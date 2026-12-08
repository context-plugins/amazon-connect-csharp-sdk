using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class CancelParticipantAuthenticationError : ApiError
{
    private readonly Optional<ParticipantConnectAccessDeniedException> _participantConnectAccessDeniedExceptionValue;

    private readonly Optional<ParticipantConnectInternalServerException> _participantConnectInternalServerExceptionValue;

    private readonly Optional<ParticipantConnectThrottlingException> _participantConnectThrottlingExceptionValue;

    private readonly Optional<ParticipantConnectValidationException> _participantConnectValidationExceptionValue;

    private CancelParticipantAuthenticationError(Optional<ParticipantConnectAccessDeniedException> participantConnectAccessDeniedExceptionValue,
        Optional<ParticipantConnectInternalServerException> participantConnectInternalServerExceptionValue,
        Optional<ParticipantConnectThrottlingException> participantConnectThrottlingExceptionValue,
        Optional<ParticipantConnectValidationException> participantConnectValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _participantConnectAccessDeniedExceptionValue = participantConnectAccessDeniedExceptionValue;
        _participantConnectInternalServerExceptionValue = participantConnectInternalServerExceptionValue;
        _participantConnectThrottlingExceptionValue = participantConnectThrottlingExceptionValue;
        _participantConnectValidationExceptionValue = participantConnectValidationExceptionValue;
    }

    private static CancelParticipantAuthenticationError AsParticipantConnectAccessDeniedException(ParticipantConnectAccessDeniedException value) =>
        new(Optional<ParticipantConnectAccessDeniedException>.Some(value), default, default, default, default);

    private static CancelParticipantAuthenticationError AsParticipantConnectInternalServerException(ParticipantConnectInternalServerException value) =>
        new(default, Optional<ParticipantConnectInternalServerException>.Some(value), default, default, default);

    private static CancelParticipantAuthenticationError AsParticipantConnectThrottlingException(ParticipantConnectThrottlingException value) =>
        new(default, default, Optional<ParticipantConnectThrottlingException>.Some(value), default, default);

    private static CancelParticipantAuthenticationError AsParticipantConnectValidationException(ParticipantConnectValidationException value) =>
        new(default, default, default, Optional<ParticipantConnectValidationException>.Some(value), default);

    private static CancelParticipantAuthenticationError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetParticipantConnectAccessDeniedException([NotNullWhen(true)] out ParticipantConnectAccessDeniedException? value) =>
        _participantConnectAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetParticipantConnectInternalServerException([NotNullWhen(true)] out ParticipantConnectInternalServerException? value) =>
        _participantConnectInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetParticipantConnectThrottlingException([NotNullWhen(true)] out ParticipantConnectThrottlingException? value) =>
        _participantConnectThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetParticipantConnectValidationException([NotNullWhen(true)] out ParticipantConnectValidationException? value) =>
        _participantConnectValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ParticipantConnectAccessDeniedException, TResult> onParticipantConnectAccessDeniedException,
        Func<ParticipantConnectInternalServerException, TResult> onParticipantConnectInternalServerException,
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
            _ when TryGetParticipantConnectThrottlingException(
                out var participantConnectThrottlingExceptionValue) => onParticipantConnectThrottlingException(
                participantConnectThrottlingExceptionValue),
            _ when TryGetParticipantConnectValidationException(
                out var participantConnectValidationExceptionValue) => onParticipantConnectValidationException(
                participantConnectValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CancelParticipantAuthenticationError)} holds no value.")
        };

    public void Match(Action<ParticipantConnectAccessDeniedException> onParticipantConnectAccessDeniedException,
        Action<ParticipantConnectInternalServerException> onParticipantConnectInternalServerException,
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
        else if (TryGetParticipantConnectThrottlingException(
            out var participantConnectThrottlingExceptionValue)) onParticipantConnectThrottlingException(
            participantConnectThrottlingExceptionValue);
        else if (TryGetParticipantConnectValidationException(
            out var participantConnectValidationExceptionValue)) onParticipantConnectValidationException(
            participantConnectValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CancelParticipantAuthenticationError)} holds no value.");
    }

    private static Task<CancelParticipantAuthenticationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ParticipantConnectValidationException>().As(AsParticipantConnectValidationException),
            403 => response.Json<ParticipantConnectAccessDeniedException>().As(
                AsParticipantConnectAccessDeniedException),
            429 => response.Json<ParticipantConnectThrottlingException>().As(AsParticipantConnectThrottlingException),
            500 => response.Json<ParticipantConnectInternalServerException>().As(
                AsParticipantConnectInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CancelParticipantAuthenticationError> Response { get; } = new(Create);
}
