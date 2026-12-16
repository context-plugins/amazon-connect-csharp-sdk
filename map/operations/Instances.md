<!-- Generated file — do not edit; regenerated with the SDK. -->

# Instances — operations

Accessor: `client.Instances` · Source: `src/AmazonConnect/Api/Instances.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInstance

- **Auth**: `options.Sigv4`
- **Signature**: `CreateInstance(CreateInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateInstanceResponse`
- **Result**: `Task<ApiResult<CreateInstanceResponse, CreateInstanceError>> CreateInstanceAsResult(CreateInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateInstanceRequest` | `src/AmazonConnect/Requests/Instances/CreateInstanceRequest.cs` |
| `InstanceRequest` | `src/AmazonConnect/Models/InstanceRequest.cs` |
| `CreateInstanceResponse` | `src/AmazonConnect/Models/CreateInstanceResponse.cs` |
| `CreateInstanceError` | `src/AmazonConnect/Errors/CreateInstanceError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteInstance

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInstance(DeleteInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteInstanceError>> DeleteInstanceAsResult(DeleteInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInstanceRequest` | `src/AmazonConnect/Requests/Instances/DeleteInstanceRequest.cs` |
| `DeleteInstanceError` | `src/AmazonConnect/Errors/DeleteInstanceError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeInstance

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInstance(DescribeInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `DescribeInstanceResponse`
- **Result**: `Task<ApiResult<DescribeInstanceResponse, DescribeInstanceError>> DescribeInstanceAsResult(DescribeInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInstanceRequest` | `src/AmazonConnect/Requests/Instances/DescribeInstanceRequest.cs` |
| `DescribeInstanceResponse` | `src/AmazonConnect/Models/DescribeInstanceResponse.cs` |
| `DescribeInstanceError` | `src/AmazonConnect/Errors/DescribeInstanceError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListInstances

- **Auth**: `options.Sigv4`
- **Signature**: `ListInstances(ListInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListInstancesResponse`
- **Result**: `Task<ApiResult<ListInstancesResponse, ListInstancesError>> ListInstancesAsResult(ListInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstancesRequest` | `src/AmazonConnect/Requests/Instances/ListInstancesRequest.cs` |
| `ListInstancesResponse` | `src/AmazonConnect/Models/ListInstancesResponse.cs` |
| `ListInstancesError` | `src/AmazonConnect/Errors/ListInstancesError.cs` |
| `InvalidRequestException` | `src/AmazonConnect/Models/InvalidRequestException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

