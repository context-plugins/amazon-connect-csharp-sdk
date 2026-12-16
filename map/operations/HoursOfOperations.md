<!-- Generated file — do not edit; regenerated with the SDK. -->

# HoursOfOperations — operations

Accessor: `client.HoursOfOperations` · Source: `src/AmazonConnect/Api/HoursOfOperations.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateHoursOfOperation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateHoursOfOperation(CreateHoursOfOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateHoursOfOperationResponse`
- **Result**: `Task<ApiResult<CreateHoursOfOperationResponse, CreateHoursOfOperationError>> CreateHoursOfOperationAsResult(CreateHoursOfOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateHoursOfOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateHoursOfOperationRequest` | `src/AmazonConnect/Requests/HoursOfOperations/CreateHoursOfOperationRequest.cs` |
| `HoursOfOperationsRequest` | `src/AmazonConnect/Models/HoursOfOperationsRequest.cs` |
| `CreateHoursOfOperationResponse` | `src/AmazonConnect/Models/CreateHoursOfOperationResponse.cs` |
| `CreateHoursOfOperationError` | `src/AmazonConnect/Errors/CreateHoursOfOperationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteHoursOfOperation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteHoursOfOperation(DeleteHoursOfOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `HoursOfOperationId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteHoursOfOperationError>> DeleteHoursOfOperationAsResult(DeleteHoursOfOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteHoursOfOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteHoursOfOperationRequest` | `src/AmazonConnect/Requests/HoursOfOperations/DeleteHoursOfOperationRequest.cs` |
| `DeleteHoursOfOperationError` | `src/AmazonConnect/Errors/DeleteHoursOfOperationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeHoursOfOperation

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeHoursOfOperation(DescribeHoursOfOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `HoursOfOperationId`
- **Returns**: `DescribeHoursOfOperationResponse`
- **Result**: `Task<ApiResult<DescribeHoursOfOperationResponse, DescribeHoursOfOperationError>> DescribeHoursOfOperationAsResult(DescribeHoursOfOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeHoursOfOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeHoursOfOperationRequest` | `src/AmazonConnect/Requests/HoursOfOperations/DescribeHoursOfOperationRequest.cs` |
| `DescribeHoursOfOperationResponse` | `src/AmazonConnect/Models/DescribeHoursOfOperationResponse.cs` |
| `DescribeHoursOfOperationError` | `src/AmazonConnect/Errors/DescribeHoursOfOperationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListHoursOfOperations

- **Auth**: `options.Sigv4`
- **Signature**: `ListHoursOfOperations(ListHoursOfOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListHoursOfOperationsResponse`
- **Result**: `Task<ApiResult<ListHoursOfOperationsResponse, ListHoursOfOperationsError>> ListHoursOfOperationsAsResult(ListHoursOfOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListHoursOfOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHoursOfOperationsRequest` | `src/AmazonConnect/Requests/HoursOfOperations/ListHoursOfOperationsRequest.cs` |
| `ListHoursOfOperationsResponse` | `src/AmazonConnect/Models/ListHoursOfOperationsResponse.cs` |
| `ListHoursOfOperationsError` | `src/AmazonConnect/Errors/ListHoursOfOperationsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateHoursOfOperation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateHoursOfOperation(UpdateHoursOfOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `HoursOfOperationId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateHoursOfOperationError>> UpdateHoursOfOperationAsResult(UpdateHoursOfOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateHoursOfOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateHoursOfOperationRequest` | `src/AmazonConnect/Requests/HoursOfOperations/UpdateHoursOfOperationRequest.cs` |
| `HoursOfOperationsRequestUpdateHoursOfOperation` | `src/AmazonConnect/Models/HoursOfOperationsRequestUpdateHoursOfOperation.cs` |
| `UpdateHoursOfOperationError` | `src/AmazonConnect/Errors/UpdateHoursOfOperationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateQueueHoursOfOperation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateQueueHoursOfOperation(UpdateQueueHoursOfOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QueueId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateQueueHoursOfOperationError>> UpdateQueueHoursOfOperationAsResult(UpdateQueueHoursOfOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateQueueHoursOfOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateQueueHoursOfOperationRequest` | `src/AmazonConnect/Requests/HoursOfOperations/UpdateQueueHoursOfOperationRequest.cs` |
| `QueuesHoursOfOperationRequest` | `src/AmazonConnect/Models/QueuesHoursOfOperationRequest.cs` |
| `UpdateQueueHoursOfOperationError` | `src/AmazonConnect/Errors/UpdateQueueHoursOfOperationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

