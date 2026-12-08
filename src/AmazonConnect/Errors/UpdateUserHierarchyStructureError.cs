using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class UpdateUserHierarchyStructureError : ApiError
{
    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidParameterException> _invalidParameterExceptionValue;

    private readonly Optional<ResourceInUseExceptionAmazonConnectServiceOperationsApi> _resourceInUseExceptionAmazonConnectServiceOperationsApiValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private UpdateUserHierarchyStructureError(Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidParameterException> invalidParameterExceptionValue,
        Optional<ResourceInUseExceptionAmazonConnectServiceOperationsApi> resourceInUseExceptionAmazonConnectServiceOperationsApiValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidParameterExceptionValue = invalidParameterExceptionValue;
        _resourceInUseExceptionAmazonConnectServiceOperationsApiValue =
            resourceInUseExceptionAmazonConnectServiceOperationsApiValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static UpdateUserHierarchyStructureError AsInternalServiceException(InternalServiceException value) =>
        new(Optional<InternalServiceException>.Some(value), default, default, default, default, default);

    private static UpdateUserHierarchyStructureError AsInvalidParameterException(InvalidParameterException value) =>
        new(default, Optional<InvalidParameterException>.Some(value), default, default, default, default);

    private static UpdateUserHierarchyStructureError AsResourceInUseExceptionAmazonConnectServiceOperationsApi(ResourceInUseExceptionAmazonConnectServiceOperationsApi value) =>
        new(
            default,
            default,
            Optional<ResourceInUseExceptionAmazonConnectServiceOperationsApi>.Some(value),
            default,
            default,
            default);

    private static UpdateUserHierarchyStructureError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static UpdateUserHierarchyStructureError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static UpdateUserHierarchyStructureError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value) =>
        _invalidParameterExceptionValue.TryGetValue(out value);

    public bool TryGetResourceInUseExceptionAmazonConnectServiceOperationsApi([NotNullWhen(true)] out ResourceInUseExceptionAmazonConnectServiceOperationsApi? value) =>
        _resourceInUseExceptionAmazonConnectServiceOperationsApiValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidParameterException, TResult> onInvalidParameterException,
        Func<ResourceInUseExceptionAmazonConnectServiceOperationsApi, TResult> onResourceInUseExceptionAmazonConnectServiceOperationsApi,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetInvalidParameterException(
                out var invalidParameterExceptionValue) => onInvalidParameterException(invalidParameterExceptionValue),
            _ when TryGetResourceInUseExceptionAmazonConnectServiceOperationsApi(
                out var resourceInUseExceptionAmazonConnectServiceOperationsApiValue) => onResourceInUseExceptionAmazonConnectServiceOperationsApi(
                resourceInUseExceptionAmazonConnectServiceOperationsApiValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateUserHierarchyStructureError)} holds no value.")
        };

    public void Match(Action<InternalServiceException> onInternalServiceException,
        Action<InvalidParameterException> onInvalidParameterException,
        Action<ResourceInUseExceptionAmazonConnectServiceOperationsApi> onResourceInUseExceptionAmazonConnectServiceOperationsApi,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidParameterException(out var invalidParameterExceptionValue)) onInvalidParameterException(
            invalidParameterExceptionValue);
        else if (TryGetResourceInUseExceptionAmazonConnectServiceOperationsApi(
            out var resourceInUseExceptionAmazonConnectServiceOperationsApiValue)) onResourceInUseExceptionAmazonConnectServiceOperationsApi(
            resourceInUseExceptionAmazonConnectServiceOperationsApiValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateUserHierarchyStructureError)} holds no value.");
    }

    private static Task<UpdateUserHierarchyStructureError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidParameterException>().As(AsInvalidParameterException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ResourceInUseExceptionAmazonConnectServiceOperationsApi>().As(
                AsResourceInUseExceptionAmazonConnectServiceOperationsApi),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateUserHierarchyStructureError> Response { get; } = new(Create);
}
