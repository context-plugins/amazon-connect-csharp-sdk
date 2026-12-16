<!-- Generated file — do not edit; regenerated with the SDK. -->

# Overrides — operations

Accessor: `client.Overrides` · Source: `src/AmazonConnect/Api/Overrides.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateHoursOfOperationOverride

- **Auth**: `options.Sigv4`
- **Signature**: `CreateHoursOfOperationOverride(CreateHoursOfOperationOverrideRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `HoursOfOperationId`
- **Returns**: `CreateHoursOfOperationOverrideResponse`
- **Result**: `Task<ApiResult<CreateHoursOfOperationOverrideResponse, CreateHoursOfOperationOverrideError>> CreateHoursOfOperationOverrideAsResult(CreateHoursOfOperationOverrideRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateHoursOfOperationOverrideError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateHoursOfOperationOverrideRequest` | `src/AmazonConnect/Requests/Overrides/CreateHoursOfOperationOverrideRequest.cs` |
| `HoursOfOperationsOverridesRequest` | `src/AmazonConnect/Models/HoursOfOperationsOverridesRequest.cs` |
| `CreateHoursOfOperationOverrideResponse` | `src/AmazonConnect/Models/CreateHoursOfOperationOverrideResponse.cs` |
| `CreateHoursOfOperationOverrideError` | `src/AmazonConnect/Errors/CreateHoursOfOperationOverrideError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteHoursOfOperationOverride

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteHoursOfOperationOverride(DeleteHoursOfOperationOverrideRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `HoursOfOperationId`, `HoursOfOperationOverrideId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteHoursOfOperationOverrideError>> DeleteHoursOfOperationOverrideAsResult(DeleteHoursOfOperationOverrideRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteHoursOfOperationOverrideError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteHoursOfOperationOverrideRequest` | `src/AmazonConnect/Requests/Overrides/DeleteHoursOfOperationOverrideRequest.cs` |
| `DeleteHoursOfOperationOverrideError` | `src/AmazonConnect/Errors/DeleteHoursOfOperationOverrideError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeHoursOfOperationOverride

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeHoursOfOperationOverride(DescribeHoursOfOperationOverrideRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `HoursOfOperationId`, `HoursOfOperationOverrideId`
- **Returns**: `DescribeHoursOfOperationOverrideResponse`
- **Result**: `Task<ApiResult<DescribeHoursOfOperationOverrideResponse, DescribeHoursOfOperationOverrideError>> DescribeHoursOfOperationOverrideAsResult(DescribeHoursOfOperationOverrideRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeHoursOfOperationOverrideError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeHoursOfOperationOverrideRequest` | `src/AmazonConnect/Requests/Overrides/DescribeHoursOfOperationOverrideRequest.cs` |
| `DescribeHoursOfOperationOverrideResponse` | `src/AmazonConnect/Models/DescribeHoursOfOperationOverrideResponse.cs` |
| `DescribeHoursOfOperationOverrideError` | `src/AmazonConnect/Errors/DescribeHoursOfOperationOverrideError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListHoursOfOperationOverrides

- **Auth**: `options.Sigv4`
- **Signature**: `ListHoursOfOperationOverrides(ListHoursOfOperationOverridesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `HoursOfOperationId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListHoursOfOperationOverridesResponse`
- **Result**: `Task<ApiResult<ListHoursOfOperationOverridesResponse, ListHoursOfOperationOverridesError>> ListHoursOfOperationOverridesAsResult(ListHoursOfOperationOverridesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListHoursOfOperationOverridesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHoursOfOperationOverridesRequest` | `src/AmazonConnect/Requests/Overrides/ListHoursOfOperationOverridesRequest.cs` |
| `ListHoursOfOperationOverridesResponse` | `src/AmazonConnect/Models/ListHoursOfOperationOverridesResponse.cs` |
| `ListHoursOfOperationOverridesError` | `src/AmazonConnect/Errors/ListHoursOfOperationOverridesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateHoursOfOperationOverride

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateHoursOfOperationOverride(UpdateHoursOfOperationOverrideRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `HoursOfOperationId`, `HoursOfOperationOverrideId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateHoursOfOperationOverrideError>> UpdateHoursOfOperationOverrideAsResult(UpdateHoursOfOperationOverrideRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateHoursOfOperationOverrideError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConditionalOperationFailedException([NotNullWhen(true)] out ConditionalOperationFailedException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateHoursOfOperationOverrideRequest` | `src/AmazonConnect/Requests/Overrides/UpdateHoursOfOperationOverrideRequest.cs` |
| `HoursOfOperationsOverridesHoursOfOperationOverrideIdRequest` | `src/AmazonConnect/Models/HoursOfOperationsOverridesHoursOfOperationOverrideIdRequest.cs` |
| `UpdateHoursOfOperationOverrideError` | `src/AmazonConnect/Errors/UpdateHoursOfOperationOverrideError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConditionalOperationFailedException` | `src/AmazonConnect/Models/ConditionalOperationFailedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

