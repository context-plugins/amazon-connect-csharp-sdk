<!-- Generated file — do not edit; regenerated with the SDK. -->

# QuickConnects — operations

Accessor: `client.QuickConnects` · Source: `src/AmazonConnect/Api/QuickConnects.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateQuickConnect

- **Auth**: `options.Sigv4`
- **Signature**: `CreateQuickConnect(CreateQuickConnectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateQuickConnectResponse`
- **Result**: `Task<ApiResult<CreateQuickConnectResponse, CreateQuickConnectError>> CreateQuickConnectAsResult(CreateQuickConnectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateQuickConnectError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateQuickConnectRequest` | `src/AmazonConnect/Requests/QuickConnects/CreateQuickConnectRequest.cs` |
| `QuickConnectsRequest` | `src/AmazonConnect/Models/QuickConnectsRequest.cs` |
| `CreateQuickConnectResponse` | `src/AmazonConnect/Models/CreateQuickConnectResponse.cs` |
| `CreateQuickConnectError` | `src/AmazonConnect/Errors/CreateQuickConnectError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteQuickConnect

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteQuickConnect(DeleteQuickConnectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QuickConnectId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteQuickConnectError>> DeleteQuickConnectAsResult(DeleteQuickConnectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteQuickConnectError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteQuickConnectRequest` | `src/AmazonConnect/Requests/QuickConnects/DeleteQuickConnectRequest.cs` |
| `DeleteQuickConnectError` | `src/AmazonConnect/Errors/DeleteQuickConnectError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeQuickConnect

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeQuickConnect(DescribeQuickConnectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QuickConnectId`
- **Returns**: `DescribeQuickConnectResponse`
- **Result**: `Task<ApiResult<DescribeQuickConnectResponse, DescribeQuickConnectError>> DescribeQuickConnectAsResult(DescribeQuickConnectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeQuickConnectError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeQuickConnectRequest` | `src/AmazonConnect/Requests/QuickConnects/DescribeQuickConnectRequest.cs` |
| `DescribeQuickConnectResponse` | `src/AmazonConnect/Models/DescribeQuickConnectResponse.cs` |
| `DescribeQuickConnectError` | `src/AmazonConnect/Errors/DescribeQuickConnectError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListQueueQuickConnects

- **Auth**: `options.Sigv4`
- **Signature**: `ListQueueQuickConnects(ListQueueQuickConnectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QueueId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListQueueQuickConnectsResponse`
- **Result**: `Task<ApiResult<ListQueueQuickConnectsResponse, ListQueueQuickConnectsError>> ListQueueQuickConnectsAsResult(ListQueueQuickConnectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListQueueQuickConnectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQueueQuickConnectsRequest` | `src/AmazonConnect/Requests/QuickConnects/ListQueueQuickConnectsRequest.cs` |
| `ListQueueQuickConnectsResponse` | `src/AmazonConnect/Models/ListQueueQuickConnectsResponse.cs` |
| `ListQueueQuickConnectsError` | `src/AmazonConnect/Errors/ListQueueQuickConnectsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListQuickConnects

- **Auth**: `options.Sigv4`
- **Signature**: `ListQuickConnects(ListQuickConnectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `QuickConnectTypes` ← `QuickConnectTypes`
- **Returns**: `ListQuickConnectsResponse`
- **Result**: `Task<ApiResult<ListQuickConnectsResponse, ListQuickConnectsError>> ListQuickConnectsAsResult(ListQuickConnectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListQuickConnectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQuickConnectsRequest` | `src/AmazonConnect/Requests/QuickConnects/ListQuickConnectsRequest.cs` |
| `QuickConnectTypeListQuickConnects` | `src/AmazonConnect/Models/Enums/QuickConnectTypeListQuickConnects.cs` |
| `ListQuickConnectsResponse` | `src/AmazonConnect/Models/ListQuickConnectsResponse.cs` |
| `ListQuickConnectsError` | `src/AmazonConnect/Errors/ListQuickConnectsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

