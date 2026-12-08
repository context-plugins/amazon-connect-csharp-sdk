using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class BatchPutFieldOptionsError : ApiError
{
    private readonly Optional<CasesAccessDeniedException> _casesAccessDeniedExceptionValue;

    private readonly Optional<CasesResourceNotFoundException> _casesResourceNotFoundExceptionValue;

    private readonly Optional<CasesServiceQuotaExceededException> _casesServiceQuotaExceededExceptionValue;

    private readonly Optional<CasesThrottlingException> _casesThrottlingExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private BatchPutFieldOptionsError(Optional<CasesAccessDeniedException> casesAccessDeniedExceptionValue,
        Optional<CasesResourceNotFoundException> casesResourceNotFoundExceptionValue,
        Optional<CasesServiceQuotaExceededException> casesServiceQuotaExceededExceptionValue,
        Optional<CasesThrottlingException> casesThrottlingExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _casesAccessDeniedExceptionValue = casesAccessDeniedExceptionValue;
        _casesResourceNotFoundExceptionValue = casesResourceNotFoundExceptionValue;
        _casesServiceQuotaExceededExceptionValue = casesServiceQuotaExceededExceptionValue;
        _casesThrottlingExceptionValue = casesThrottlingExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static BatchPutFieldOptionsError AsCasesAccessDeniedException(CasesAccessDeniedException value) =>
        new(Optional<CasesAccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static BatchPutFieldOptionsError AsCasesResourceNotFoundException(CasesResourceNotFoundException value) =>
        new(default, Optional<CasesResourceNotFoundException>.Some(value), default, default, default, default, default);

    private static BatchPutFieldOptionsError AsCasesServiceQuotaExceededException(CasesServiceQuotaExceededException value) =>
        new(
            default,
            default,
            Optional<CasesServiceQuotaExceededException>.Some(value),
            default,
            default,
            default,
            default);

    private static BatchPutFieldOptionsError AsCasesThrottlingException(CasesThrottlingException value) =>
        new(default, default, default, Optional<CasesThrottlingException>.Some(value), default, default, default);

    private static BatchPutFieldOptionsError AsInternalServerException(InternalServerException value) =>
        new(default, default, default, default, Optional<InternalServerException>.Some(value), default, default);

    private static BatchPutFieldOptionsError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, default, default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static BatchPutFieldOptionsError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value) =>
        _casesAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value) =>
        _casesResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetCasesServiceQuotaExceededException([NotNullWhen(true)] out CasesServiceQuotaExceededException? value) =>
        _casesServiceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value) =>
        _casesThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CasesAccessDeniedException, TResult> onCasesAccessDeniedException,
        Func<CasesResourceNotFoundException, TResult> onCasesResourceNotFoundException,
        Func<CasesServiceQuotaExceededException, TResult> onCasesServiceQuotaExceededException,
        Func<CasesThrottlingException, TResult> onCasesThrottlingException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCasesAccessDeniedException(
                out var casesAccessDeniedExceptionValue) => onCasesAccessDeniedException(
                casesAccessDeniedExceptionValue),
            _ when TryGetCasesResourceNotFoundException(
                out var casesResourceNotFoundExceptionValue) => onCasesResourceNotFoundException(
                casesResourceNotFoundExceptionValue),
            _ when TryGetCasesServiceQuotaExceededException(
                out var casesServiceQuotaExceededExceptionValue) => onCasesServiceQuotaExceededException(
                casesServiceQuotaExceededExceptionValue),
            _ when TryGetCasesThrottlingException(out var casesThrottlingExceptionValue) => onCasesThrottlingException(
                casesThrottlingExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(BatchPutFieldOptionsError)} holds no value.")
        };

    public void Match(Action<CasesAccessDeniedException> onCasesAccessDeniedException,
        Action<CasesResourceNotFoundException> onCasesResourceNotFoundException,
        Action<CasesServiceQuotaExceededException> onCasesServiceQuotaExceededException,
        Action<CasesThrottlingException> onCasesThrottlingException,
        Action<InternalServerException> onInternalServerException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetCasesAccessDeniedException(out var casesAccessDeniedExceptionValue)) onCasesAccessDeniedException(
            casesAccessDeniedExceptionValue);
        else if (TryGetCasesResourceNotFoundException(
            out var casesResourceNotFoundExceptionValue)) onCasesResourceNotFoundException(
            casesResourceNotFoundExceptionValue);
        else if (TryGetCasesServiceQuotaExceededException(
            out var casesServiceQuotaExceededExceptionValue)) onCasesServiceQuotaExceededException(
            casesServiceQuotaExceededExceptionValue);
        else if (TryGetCasesThrottlingException(out var casesThrottlingExceptionValue)) onCasesThrottlingException(
            casesThrottlingExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(BatchPutFieldOptionsError)} holds no value.");
    }

    private static Task<BatchPutFieldOptionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            402 => response.Json<CasesServiceQuotaExceededException>().As(AsCasesServiceQuotaExceededException),
            403 => response.Json<CasesAccessDeniedException>().As(AsCasesAccessDeniedException),
            404 => response.Json<CasesResourceNotFoundException>().As(AsCasesResourceNotFoundException),
            429 => response.Json<CasesThrottlingException>().As(AsCasesThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<BatchPutFieldOptionsError> Response { get; } = new(Create);
}
