using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class GetCampaignStateBatchError : ApiError
{
    private readonly Optional<ConnectCampaignsAccessDeniedException> _connectCampaignsAccessDeniedExceptionValue;

    private readonly Optional<ConnectCampaignsInternalServerException> _connectCampaignsInternalServerExceptionValue;

    private readonly Optional<ConnectCampaignsThrottlingException> _connectCampaignsThrottlingExceptionValue;

    private readonly Optional<ConnectCampaignsValidationException> _connectCampaignsValidationExceptionValue;

    private GetCampaignStateBatchError(Optional<ConnectCampaignsAccessDeniedException> connectCampaignsAccessDeniedExceptionValue,
        Optional<ConnectCampaignsInternalServerException> connectCampaignsInternalServerExceptionValue,
        Optional<ConnectCampaignsThrottlingException> connectCampaignsThrottlingExceptionValue,
        Optional<ConnectCampaignsValidationException> connectCampaignsValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _connectCampaignsAccessDeniedExceptionValue = connectCampaignsAccessDeniedExceptionValue;
        _connectCampaignsInternalServerExceptionValue = connectCampaignsInternalServerExceptionValue;
        _connectCampaignsThrottlingExceptionValue = connectCampaignsThrottlingExceptionValue;
        _connectCampaignsValidationExceptionValue = connectCampaignsValidationExceptionValue;
    }

    private static GetCampaignStateBatchError AsConnectCampaignsAccessDeniedException(ConnectCampaignsAccessDeniedException value) =>
        new(Optional<ConnectCampaignsAccessDeniedException>.Some(value), default, default, default, default);

    private static GetCampaignStateBatchError AsConnectCampaignsInternalServerException(ConnectCampaignsInternalServerException value) =>
        new(default, Optional<ConnectCampaignsInternalServerException>.Some(value), default, default, default);

    private static GetCampaignStateBatchError AsConnectCampaignsThrottlingException(ConnectCampaignsThrottlingException value) =>
        new(default, default, Optional<ConnectCampaignsThrottlingException>.Some(value), default, default);

    private static GetCampaignStateBatchError AsConnectCampaignsValidationException(ConnectCampaignsValidationException value) =>
        new(default, default, default, Optional<ConnectCampaignsValidationException>.Some(value), default);

    private static GetCampaignStateBatchError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value) =>
        _connectCampaignsAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value) =>
        _connectCampaignsInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value) =>
        _connectCampaignsThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value) =>
        _connectCampaignsValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConnectCampaignsAccessDeniedException, TResult> onConnectCampaignsAccessDeniedException,
        Func<ConnectCampaignsInternalServerException, TResult> onConnectCampaignsInternalServerException,
        Func<ConnectCampaignsThrottlingException, TResult> onConnectCampaignsThrottlingException,
        Func<ConnectCampaignsValidationException, TResult> onConnectCampaignsValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConnectCampaignsAccessDeniedException(
                out var connectCampaignsAccessDeniedExceptionValue) => onConnectCampaignsAccessDeniedException(
                connectCampaignsAccessDeniedExceptionValue),
            _ when TryGetConnectCampaignsInternalServerException(
                out var connectCampaignsInternalServerExceptionValue) => onConnectCampaignsInternalServerException(
                connectCampaignsInternalServerExceptionValue),
            _ when TryGetConnectCampaignsThrottlingException(
                out var connectCampaignsThrottlingExceptionValue) => onConnectCampaignsThrottlingException(
                connectCampaignsThrottlingExceptionValue),
            _ when TryGetConnectCampaignsValidationException(
                out var connectCampaignsValidationExceptionValue) => onConnectCampaignsValidationException(
                connectCampaignsValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetCampaignStateBatchError)} holds no value.")
        };

    public void Match(Action<ConnectCampaignsAccessDeniedException> onConnectCampaignsAccessDeniedException,
        Action<ConnectCampaignsInternalServerException> onConnectCampaignsInternalServerException,
        Action<ConnectCampaignsThrottlingException> onConnectCampaignsThrottlingException,
        Action<ConnectCampaignsValidationException> onConnectCampaignsValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetConnectCampaignsAccessDeniedException(
            out var connectCampaignsAccessDeniedExceptionValue)) onConnectCampaignsAccessDeniedException(
            connectCampaignsAccessDeniedExceptionValue);
        else if (TryGetConnectCampaignsInternalServerException(
            out var connectCampaignsInternalServerExceptionValue)) onConnectCampaignsInternalServerException(
            connectCampaignsInternalServerExceptionValue);
        else if (TryGetConnectCampaignsThrottlingException(
            out var connectCampaignsThrottlingExceptionValue)) onConnectCampaignsThrottlingException(
            connectCampaignsThrottlingExceptionValue);
        else if (TryGetConnectCampaignsValidationException(
            out var connectCampaignsValidationExceptionValue)) onConnectCampaignsValidationException(
            connectCampaignsValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetCampaignStateBatchError)} holds no value.");
    }

    private static Task<GetCampaignStateBatchError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ConnectCampaignsValidationException>().As(AsConnectCampaignsValidationException),
            403 => response.Json<ConnectCampaignsAccessDeniedException>().As(AsConnectCampaignsAccessDeniedException),
            429 => response.Json<ConnectCampaignsThrottlingException>().As(AsConnectCampaignsThrottlingException),
            500 => response.Json<ConnectCampaignsInternalServerException>().As(
                AsConnectCampaignsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetCampaignStateBatchError> Response { get; } = new(Create);
}
