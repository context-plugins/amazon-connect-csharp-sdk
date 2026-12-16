<!-- Generated file — do not edit; regenerated with the SDK. -->

# StorageConfig — operations

Accessor: `client.StorageConfig` · Source: `src/AmazonConnect/Api/StorageConfig.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateInstanceStorageConfig

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateInstanceStorageConfig(AssociateInstanceStorageConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `AssociateInstanceStorageConfigResponse`
- **Result**: `Task<ApiResult<AssociateInstanceStorageConfigResponse, AssociateInstanceStorageConfigError>> AssociateInstanceStorageConfigAsResult(AssociateInstanceStorageConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateInstanceStorageConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateInstanceStorageConfigRequest` | `src/AmazonConnect/Requests/StorageConfig/AssociateInstanceStorageConfigRequest.cs` |
| `InstanceStorageConfigRequest` | `src/AmazonConnect/Models/InstanceStorageConfigRequest.cs` |
| `AssociateInstanceStorageConfigResponse` | `src/AmazonConnect/Models/AssociateInstanceStorageConfigResponse.cs` |
| `AssociateInstanceStorageConfigError` | `src/AmazonConnect/Errors/AssociateInstanceStorageConfigError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeInstanceStorageConfig

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInstanceStorageConfig(DescribeInstanceStorageConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `AssociationId`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`
- **Returns**: `DescribeInstanceStorageConfigResponse`
- **Result**: `Task<ApiResult<DescribeInstanceStorageConfigResponse, DescribeInstanceStorageConfigError>> DescribeInstanceStorageConfigAsResult(DescribeInstanceStorageConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeInstanceStorageConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInstanceStorageConfigRequest` | `src/AmazonConnect/Requests/StorageConfig/DescribeInstanceStorageConfigRequest.cs` |
| `ResourceTypeVariantZypxlp` | `src/AmazonConnect/Models/Enums/ResourceTypeVariantZypxlp.cs` |
| `DescribeInstanceStorageConfigResponse` | `src/AmazonConnect/Models/DescribeInstanceStorageConfigResponse.cs` |
| `DescribeInstanceStorageConfigError` | `src/AmazonConnect/Errors/DescribeInstanceStorageConfigError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DisassociateInstanceStorageConfig

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateInstanceStorageConfig(DisassociateInstanceStorageConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `AssociationId`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`, `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateInstanceStorageConfigError>> DisassociateInstanceStorageConfigAsResult(DisassociateInstanceStorageConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateInstanceStorageConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateInstanceStorageConfigRequest` | `src/AmazonConnect/Requests/StorageConfig/DisassociateInstanceStorageConfigRequest.cs` |
| `ResourceTypeVariantZypxlp` | `src/AmazonConnect/Models/Enums/ResourceTypeVariantZypxlp.cs` |
| `DisassociateInstanceStorageConfigError` | `src/AmazonConnect/Errors/DisassociateInstanceStorageConfigError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListInstanceStorageConfigs2

- **Auth**: `options.Sigv4`
- **Signature**: `ListInstanceStorageConfigs2(ListInstanceStorageConfigs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListInstanceStorageConfigsResponse`
- **Result**: `Task<ApiResult<ListInstanceStorageConfigsResponse, ListInstanceStorageConfigs2Error>> ListInstanceStorageConfigs2AsResult(ListInstanceStorageConfigs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInstanceStorageConfigs2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstanceStorageConfigs2Request` | `src/AmazonConnect/Requests/StorageConfig/ListInstanceStorageConfigs2Request.cs` |
| `ResourceTypeVariantZypxlp` | `src/AmazonConnect/Models/Enums/ResourceTypeVariantZypxlp.cs` |
| `ListInstanceStorageConfigsResponse` | `src/AmazonConnect/Models/ListInstanceStorageConfigsResponse.cs` |
| `ListInstanceStorageConfigs2Error` | `src/AmazonConnect/Errors/ListInstanceStorageConfigs2Error.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateInstanceStorageConfig

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateInstanceStorageConfig(UpdateInstanceStorageConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `AssociationId`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateInstanceStorageConfigError>> UpdateInstanceStorageConfigAsResult(UpdateInstanceStorageConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateInstanceStorageConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateInstanceStorageConfigRequest` | `src/AmazonConnect/Requests/StorageConfig/UpdateInstanceStorageConfigRequest.cs` |
| `ResourceTypeVariantZypxlp` | `src/AmazonConnect/Models/Enums/ResourceTypeVariantZypxlp.cs` |
| `InstanceStorageConfigRequestUpdateInstanceStorageConfig` | `src/AmazonConnect/Models/InstanceStorageConfigRequestUpdateInstanceStorageConfig.cs` |
| `UpdateInstanceStorageConfigError` | `src/AmazonConnect/Errors/UpdateInstanceStorageConfigError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

