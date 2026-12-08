using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError : ApiError
{
    private readonly Optional<ConnectCampaignsAccessDeniedException> _connectCampaignsAccessDeniedExceptionValue;

    private readonly Optional<ConnectCampaignsInternalServerException> _connectCampaignsInternalServerExceptionValue;

    private readonly Optional<ConnectCampaignsResourceNotFoundException> _connectCampaignsResourceNotFoundExceptionValue;

    private readonly Optional<ConnectCampaignsThrottlingException> _connectCampaignsThrottlingExceptionValue;

    private readonly Optional<ConnectCampaignsValidationException> _connectCampaignsValidationExceptionValue;

    private readonly Optional<InvalidStateException> _invalidStateExceptionValue;

    private DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError(Optional<ConnectCampaignsAccessDeniedException> connectCampaignsAccessDeniedExceptionValue,
        Optional<ConnectCampaignsInternalServerException> connectCampaignsInternalServerExceptionValue,
        Optional<ConnectCampaignsResourceNotFoundException> connectCampaignsResourceNotFoundExceptionValue,
        Optional<ConnectCampaignsThrottlingException> connectCampaignsThrottlingExceptionValue,
        Optional<ConnectCampaignsValidationException> connectCampaignsValidationExceptionValue,
        Optional<InvalidStateException> invalidStateExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _connectCampaignsAccessDeniedExceptionValue = connectCampaignsAccessDeniedExceptionValue;
        _connectCampaignsInternalServerExceptionValue = connectCampaignsInternalServerExceptionValue;
        _connectCampaignsResourceNotFoundExceptionValue = connectCampaignsResourceNotFoundExceptionValue;
        _connectCampaignsThrottlingExceptionValue = connectCampaignsThrottlingExceptionValue;
        _connectCampaignsValidationExceptionValue = connectCampaignsValidationExceptionValue;
        _invalidStateExceptionValue = invalidStateExceptionValue;
    }

    private static DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError AsConnectCampaignsAccessDeniedException(ConnectCampaignsAccessDeniedException value) =>
        new(
            Optional<ConnectCampaignsAccessDeniedException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError AsConnectCampaignsInternalServerException(ConnectCampaignsInternalServerException value) =>
        new(
            default,
            Optional<ConnectCampaignsInternalServerException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError AsConnectCampaignsResourceNotFoundException(ConnectCampaignsResourceNotFoundException value) =>
        new(
            default,
            default,
            Optional<ConnectCampaignsResourceNotFoundException>.Some(value),
            default,
            default,
            default,
            default);

    private static DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError AsConnectCampaignsThrottlingException(ConnectCampaignsThrottlingException value) =>
        new(
            default,
            default,
            default,
            Optional<ConnectCampaignsThrottlingException>.Some(value),
            default,
            default,
            default);

    private static DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError AsConnectCampaignsValidationException(ConnectCampaignsValidationException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<ConnectCampaignsValidationException>.Some(value),
            default,
            default);

    private static DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError AsInvalidStateException(InvalidStateException value) =>
        new(default, default, default, default, default, Optional<InvalidStateException>.Some(value), default);

    private static DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value) =>
        _connectCampaignsAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value) =>
        _connectCampaignsInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value) =>
        _connectCampaignsResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value) =>
        _connectCampaignsThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value) =>
        _connectCampaignsValidationExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidStateException([NotNullWhen(true)] out InvalidStateException? value) =>
        _invalidStateExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConnectCampaignsAccessDeniedException, TResult> onConnectCampaignsAccessDeniedException,
        Func<ConnectCampaignsInternalServerException, TResult> onConnectCampaignsInternalServerException,
        Func<ConnectCampaignsResourceNotFoundException, TResult> onConnectCampaignsResourceNotFoundException,
        Func<ConnectCampaignsThrottlingException, TResult> onConnectCampaignsThrottlingException,
        Func<ConnectCampaignsValidationException, TResult> onConnectCampaignsValidationException,
        Func<InvalidStateException, TResult> onInvalidStateException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConnectCampaignsAccessDeniedException(
                out var connectCampaignsAccessDeniedExceptionValue) => onConnectCampaignsAccessDeniedException(
                connectCampaignsAccessDeniedExceptionValue),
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
            _ when TryGetInvalidStateException(out var invalidStateExceptionValue) => onInvalidStateException(
                invalidStateExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError)} holds no value.")
        };

    public void Match(Action<ConnectCampaignsAccessDeniedException> onConnectCampaignsAccessDeniedException,
        Action<ConnectCampaignsInternalServerException> onConnectCampaignsInternalServerException,
        Action<ConnectCampaignsResourceNotFoundException> onConnectCampaignsResourceNotFoundException,
        Action<ConnectCampaignsThrottlingException> onConnectCampaignsThrottlingException,
        Action<ConnectCampaignsValidationException> onConnectCampaignsValidationException,
        Action<InvalidStateException> onInvalidStateException,
        Action<RawError> otherwise)
    {
        if (TryGetConnectCampaignsAccessDeniedException(
            out var connectCampaignsAccessDeniedExceptionValue)) onConnectCampaignsAccessDeniedException(
            connectCampaignsAccessDeniedExceptionValue);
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
        else if (TryGetInvalidStateException(out var invalidStateExceptionValue)) onInvalidStateException(
            invalidStateExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError)} holds no value.");
    }

    private static Task<DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ConnectCampaignsValidationException>().As(AsConnectCampaignsValidationException),
            403 => response.Json<ConnectCampaignsAccessDeniedException>().As(AsConnectCampaignsAccessDeniedException),
            404 => response.Json<ConnectCampaignsResourceNotFoundException>().As(
                AsConnectCampaignsResourceNotFoundException),
            409 => response.Json<InvalidStateException>().As(AsInvalidStateException),
            429 => response.Json<ConnectCampaignsThrottlingException>().As(AsConnectCampaignsThrottlingException),
            500 => response.Json<ConnectCampaignsInternalServerException>().As(
                AsConnectCampaignsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError> Response { get; } = new(
        Create);
}
