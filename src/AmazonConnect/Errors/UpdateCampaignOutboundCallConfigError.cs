using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class UpdateCampaignOutboundCallConfigError : ApiError
{
    private readonly Optional<ConnectCampaignsAccessDeniedException> _connectCampaignsAccessDeniedExceptionValue;

    private readonly Optional<ConnectCampaignsConflictException> _connectCampaignsConflictExceptionValue;

    private readonly Optional<ConnectCampaignsInternalServerException> _connectCampaignsInternalServerExceptionValue;

    private readonly Optional<ConnectCampaignsResourceNotFoundException> _connectCampaignsResourceNotFoundExceptionValue;

    private readonly Optional<ConnectCampaignsThrottlingException> _connectCampaignsThrottlingExceptionValue;

    private readonly Optional<ConnectCampaignsValidationException> _connectCampaignsValidationExceptionValue;

    private UpdateCampaignOutboundCallConfigError(Optional<ConnectCampaignsAccessDeniedException> connectCampaignsAccessDeniedExceptionValue,
        Optional<ConnectCampaignsConflictException> connectCampaignsConflictExceptionValue,
        Optional<ConnectCampaignsInternalServerException> connectCampaignsInternalServerExceptionValue,
        Optional<ConnectCampaignsResourceNotFoundException> connectCampaignsResourceNotFoundExceptionValue,
        Optional<ConnectCampaignsThrottlingException> connectCampaignsThrottlingExceptionValue,
        Optional<ConnectCampaignsValidationException> connectCampaignsValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _connectCampaignsAccessDeniedExceptionValue = connectCampaignsAccessDeniedExceptionValue;
        _connectCampaignsConflictExceptionValue = connectCampaignsConflictExceptionValue;
        _connectCampaignsInternalServerExceptionValue = connectCampaignsInternalServerExceptionValue;
        _connectCampaignsResourceNotFoundExceptionValue = connectCampaignsResourceNotFoundExceptionValue;
        _connectCampaignsThrottlingExceptionValue = connectCampaignsThrottlingExceptionValue;
        _connectCampaignsValidationExceptionValue = connectCampaignsValidationExceptionValue;
    }

    private static UpdateCampaignOutboundCallConfigError AsConnectCampaignsAccessDeniedException(ConnectCampaignsAccessDeniedException value) =>
        new(
            Optional<ConnectCampaignsAccessDeniedException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static UpdateCampaignOutboundCallConfigError AsConnectCampaignsConflictException(ConnectCampaignsConflictException value) =>
        new(
            default,
            Optional<ConnectCampaignsConflictException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static UpdateCampaignOutboundCallConfigError AsConnectCampaignsInternalServerException(ConnectCampaignsInternalServerException value) =>
        new(
            default,
            default,
            Optional<ConnectCampaignsInternalServerException>.Some(value),
            default,
            default,
            default,
            default);

    private static UpdateCampaignOutboundCallConfigError AsConnectCampaignsResourceNotFoundException(ConnectCampaignsResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            Optional<ConnectCampaignsResourceNotFoundException>.Some(value),
            default,
            default,
            default);

    private static UpdateCampaignOutboundCallConfigError AsConnectCampaignsThrottlingException(ConnectCampaignsThrottlingException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<ConnectCampaignsThrottlingException>.Some(value),
            default,
            default);

    private static UpdateCampaignOutboundCallConfigError AsConnectCampaignsValidationException(ConnectCampaignsValidationException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ConnectCampaignsValidationException>.Some(value),
            default);

    private static UpdateCampaignOutboundCallConfigError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value) =>
        _connectCampaignsAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value) =>
        _connectCampaignsConflictExceptionValue.TryGetValue(out value);

    public bool TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value) =>
        _connectCampaignsInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value) =>
        _connectCampaignsResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value) =>
        _connectCampaignsThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value) =>
        _connectCampaignsValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConnectCampaignsAccessDeniedException, TResult> onConnectCampaignsAccessDeniedException,
        Func<ConnectCampaignsConflictException, TResult> onConnectCampaignsConflictException,
        Func<ConnectCampaignsInternalServerException, TResult> onConnectCampaignsInternalServerException,
        Func<ConnectCampaignsResourceNotFoundException, TResult> onConnectCampaignsResourceNotFoundException,
        Func<ConnectCampaignsThrottlingException, TResult> onConnectCampaignsThrottlingException,
        Func<ConnectCampaignsValidationException, TResult> onConnectCampaignsValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConnectCampaignsAccessDeniedException(
                out var connectCampaignsAccessDeniedExceptionValue) => onConnectCampaignsAccessDeniedException(
                connectCampaignsAccessDeniedExceptionValue),
            _ when TryGetConnectCampaignsConflictException(
                out var connectCampaignsConflictExceptionValue) => onConnectCampaignsConflictException(
                connectCampaignsConflictExceptionValue),
            _ when TryGetConnectCampaignsInternalServerException(
                out var connectCampaignsInternalServerExceptionValue) => onConnectCampaignsInternalServerException(
                connectCampaignsInternalServerExceptionValue),
            _ when TryGetConnectCampaignsResourceNotFoundException(
                out var connectCampaignsResourceNotFoundExceptionValue) => onConnectCampaignsResourceNotFoundException(
                connectCampaignsResourceNotFoundExceptionValue),
            _ when TryGetConnectCampaignsThrottlingException(
                out var connectCampaignsThrottlingExceptionValue) => onConnectCampaignsThrottlingException(
                connectCampaignsThrottlingExceptionValue),
            _ when TryGetConnectCampaignsValidationException(
                out var connectCampaignsValidationExceptionValue) => onConnectCampaignsValidationException(
                connectCampaignsValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateCampaignOutboundCallConfigError)} holds no value.")
        };

    public void Match(Action<ConnectCampaignsAccessDeniedException> onConnectCampaignsAccessDeniedException,
        Action<ConnectCampaignsConflictException> onConnectCampaignsConflictException,
        Action<ConnectCampaignsInternalServerException> onConnectCampaignsInternalServerException,
        Action<ConnectCampaignsResourceNotFoundException> onConnectCampaignsResourceNotFoundException,
        Action<ConnectCampaignsThrottlingException> onConnectCampaignsThrottlingException,
        Action<ConnectCampaignsValidationException> onConnectCampaignsValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetConnectCampaignsAccessDeniedException(
            out var connectCampaignsAccessDeniedExceptionValue)) onConnectCampaignsAccessDeniedException(
            connectCampaignsAccessDeniedExceptionValue);
        else if (TryGetConnectCampaignsConflictException(
            out var connectCampaignsConflictExceptionValue)) onConnectCampaignsConflictException(
            connectCampaignsConflictExceptionValue);
        else if (TryGetConnectCampaignsInternalServerException(
            out var connectCampaignsInternalServerExceptionValue)) onConnectCampaignsInternalServerException(
            connectCampaignsInternalServerExceptionValue);
        else if (TryGetConnectCampaignsResourceNotFoundException(
            out var connectCampaignsResourceNotFoundExceptionValue)) onConnectCampaignsResourceNotFoundException(
            connectCampaignsResourceNotFoundExceptionValue);
        else if (TryGetConnectCampaignsThrottlingException(
            out var connectCampaignsThrottlingExceptionValue)) onConnectCampaignsThrottlingException(
            connectCampaignsThrottlingExceptionValue);
        else if (TryGetConnectCampaignsValidationException(
            out var connectCampaignsValidationExceptionValue)) onConnectCampaignsValidationException(
            connectCampaignsValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateCampaignOutboundCallConfigError)} holds no value.");
    }

    private static Task<UpdateCampaignOutboundCallConfigError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ConnectCampaignsValidationException>().As(AsConnectCampaignsValidationException),
            403 => response.Json<ConnectCampaignsAccessDeniedException>().As(AsConnectCampaignsAccessDeniedException),
            404 => response.Json<ConnectCampaignsResourceNotFoundException>().As(
                AsConnectCampaignsResourceNotFoundException),
            409 => response.Json<ConnectCampaignsConflictException>().As(AsConnectCampaignsConflictException),
            429 => response.Json<ConnectCampaignsThrottlingException>().As(AsConnectCampaignsThrottlingException),
            500 => response.Json<ConnectCampaignsInternalServerException>().As(
                AsConnectCampaignsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateCampaignOutboundCallConfigError> Response { get; } = new(Create);
}
