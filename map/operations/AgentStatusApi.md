<!-- Generated file — do not edit; regenerated with the SDK. -->

# AgentStatusApi — operations

Accessor: `client.AgentStatusApi` · Source: `src/AmazonConnect/Api/AgentStatusApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAgentStatus

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAgentStatus(CreateAgentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateAgentStatusResponse`
- **Result**: `Task<ApiResult<CreateAgentStatusResponse, CreateAgentStatusError>> CreateAgentStatusAsResult(CreateAgentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAgentStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAgentStatusRequest` | `src/AmazonConnect/Requests/AgentStatusApi/CreateAgentStatusRequest.cs` |
| `AgentStatusRequest` | `src/AmazonConnect/Models/AgentStatusRequest.cs` |
| `CreateAgentStatusResponse` | `src/AmazonConnect/Models/CreateAgentStatusResponse.cs` |
| `CreateAgentStatusError` | `src/AmazonConnect/Errors/CreateAgentStatusError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeAgentStatus

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAgentStatus(DescribeAgentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `AgentStatusId`
- **Returns**: `DescribeAgentStatusResponse`
- **Result**: `Task<ApiResult<DescribeAgentStatusResponse, DescribeAgentStatusError>> DescribeAgentStatusAsResult(DescribeAgentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAgentStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAgentStatusRequest` | `src/AmazonConnect/Requests/AgentStatusApi/DescribeAgentStatusRequest.cs` |
| `DescribeAgentStatusResponse` | `src/AmazonConnect/Models/DescribeAgentStatusResponse.cs` |
| `DescribeAgentStatusError` | `src/AmazonConnect/Errors/DescribeAgentStatusError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListAgentStatuses

- **Auth**: `options.Sigv4`
- **Signature**: `ListAgentStatuses(ListAgentStatusesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `AgentStatusTypes` ← `AgentStatusTypes`
- **Returns**: `ListAgentStatusResponse`
- **Result**: `Task<ApiResult<ListAgentStatusResponse, ListAgentStatusesError>> ListAgentStatusesAsResult(ListAgentStatusesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAgentStatusesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAgentStatusesRequest` | `src/AmazonConnect/Requests/AgentStatusApi/ListAgentStatusesRequest.cs` |
| `AgentStatusType` | `src/AmazonConnect/Models/Enums/AgentStatusType.cs` |
| `ListAgentStatusResponse` | `src/AmazonConnect/Models/ListAgentStatusResponse.cs` |
| `ListAgentStatusesError` | `src/AmazonConnect/Errors/ListAgentStatusesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateAgentStatus

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAgentStatus(UpdateAgentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `AgentStatusId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateAgentStatusError>> UpdateAgentStatusAsResult(UpdateAgentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAgentStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAgentStatusRequest` | `src/AmazonConnect/Requests/AgentStatusApi/UpdateAgentStatusRequest.cs` |
| `AgentStatusRequestUpdateAgentStatus` | `src/AmazonConnect/Models/AgentStatusRequestUpdateAgentStatus.cs` |
| `UpdateAgentStatusError` | `src/AmazonConnect/Errors/UpdateAgentStatusError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

