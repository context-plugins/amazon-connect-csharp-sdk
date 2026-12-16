<!-- Generated file — do not edit; regenerated with the SDK. -->

# Queues — operations

Accessor: `client.Queues` · Source: `src/AmazonConnect/Api/Queues.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateQueue

- **Auth**: `options.Sigv4`
- **Signature**: `CreateQueue(CreateQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateQueueResponse`
- **Result**: `Task<ApiResult<CreateQueueResponse, CreateQueueError>> CreateQueueAsResult(CreateQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateQueueRequest` | `src/AmazonConnect/Requests/Queues/CreateQueueRequest.cs` |
| `QueuesRequest` | `src/AmazonConnect/Models/QueuesRequest.cs` |
| `CreateQueueResponse` | `src/AmazonConnect/Models/CreateQueueResponse.cs` |
| `CreateQueueError` | `src/AmazonConnect/Errors/CreateQueueError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteQueue

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteQueue(DeleteQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QueueId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteQueueError>> DeleteQueueAsResult(DeleteQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteQueueRequest` | `src/AmazonConnect/Requests/Queues/DeleteQueueRequest.cs` |
| `DeleteQueueError` | `src/AmazonConnect/Errors/DeleteQueueError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonConnect/Models/ResourceInUseException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeQueue

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeQueue(DescribeQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QueueId`
- **Returns**: `DescribeQueueResponse`
- **Result**: `Task<ApiResult<DescribeQueueResponse, DescribeQueueError>> DescribeQueueAsResult(DescribeQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeQueueRequest` | `src/AmazonConnect/Requests/Queues/DescribeQueueRequest.cs` |
| `DescribeQueueResponse` | `src/AmazonConnect/Models/DescribeQueueResponse.cs` |
| `DescribeQueueError` | `src/AmazonConnect/Errors/DescribeQueueError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListQueues2

- **Auth**: `options.Sigv4`
- **Signature**: `ListQueues2(ListQueues2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `queueTypes` ← `QueueTypes`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListQueuesResponse`
- **Result**: `Task<ApiResult<ListQueuesResponse, ListQueues2Error>> ListQueues2AsResult(ListQueues2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListQueues2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQueues2Request` | `src/AmazonConnect/Requests/Queues/ListQueues2Request.cs` |
| `QueueTypeListQueues` | `src/AmazonConnect/Models/Enums/QueueTypeListQueues.cs` |
| `ListQueuesResponse` | `src/AmazonConnect/Models/ListQueuesResponse.cs` |
| `ListQueues2Error` | `src/AmazonConnect/Errors/ListQueues2Error.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListRoutingProfileQueues

- **Auth**: `options.Sigv4`
- **Signature**: `ListRoutingProfileQueues(ListRoutingProfileQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `RoutingProfileId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListRoutingProfileQueuesResponse`
- **Result**: `Task<ApiResult<ListRoutingProfileQueuesResponse, ListRoutingProfileQueuesError>> ListRoutingProfileQueuesAsResult(ListRoutingProfileQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRoutingProfileQueuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRoutingProfileQueuesRequest` | `src/AmazonConnect/Requests/Queues/ListRoutingProfileQueuesRequest.cs` |
| `ListRoutingProfileQueuesResponse` | `src/AmazonConnect/Models/ListRoutingProfileQueuesResponse.cs` |
| `ListRoutingProfileQueuesError` | `src/AmazonConnect/Errors/ListRoutingProfileQueuesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateRoutingProfileQueues

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRoutingProfileQueues(UpdateRoutingProfileQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `RoutingProfileId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateRoutingProfileQueuesError>> UpdateRoutingProfileQueuesAsResult(UpdateRoutingProfileQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRoutingProfileQueuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRoutingProfileQueuesRequest` | `src/AmazonConnect/Requests/Queues/UpdateRoutingProfileQueuesRequest.cs` |
| `RoutingProfilesQueuesRequest` | `src/AmazonConnect/Models/RoutingProfilesQueuesRequest.cs` |
| `UpdateRoutingProfileQueuesError` | `src/AmazonConnect/Errors/UpdateRoutingProfileQueuesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

