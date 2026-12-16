<!-- Generated file — do not edit; regenerated with the SDK. -->

# AttachedFilesConfigurations — operations

Accessor: `client.AttachedFilesConfigurations` · Source: `src/AmazonConnect/Api/AttachedFilesConfigurations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeAttachedFilesConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAttachedFilesConfiguration(DescribeAttachedFilesConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `AttachmentScope`
- **Returns**: `DescribeAttachedFilesConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeAttachedFilesConfigurationResponse, DescribeAttachedFilesConfigurationError>> DescribeAttachedFilesConfigurationAsResult(DescribeAttachedFilesConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAttachedFilesConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAttachedFilesConfigurationRequest` | `src/AmazonConnect/Requests/AttachedFilesConfigurations/DescribeAttachedFilesConfigurationRequest.cs` |
| `AttachmentScopeVariantRcslei` | `src/AmazonConnect/Models/Enums/AttachmentScopeVariantRcslei.cs` |
| `DescribeAttachedFilesConfigurationResponse` | `src/AmazonConnect/Models/DescribeAttachedFilesConfigurationResponse.cs` |
| `DescribeAttachedFilesConfigurationError` | `src/AmazonConnect/Errors/DescribeAttachedFilesConfigurationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListAttachedFilesConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `ListAttachedFilesConfigurations(ListAttachedFilesConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAttachedFilesConfigurationsResponse`
- **Result**: `Task<ApiResult<ListAttachedFilesConfigurationsResponse, ListAttachedFilesConfigurationsError>> ListAttachedFilesConfigurationsAsResult(ListAttachedFilesConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAttachedFilesConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAttachedFilesConfigurationsRequest` | `src/AmazonConnect/Requests/AttachedFilesConfigurations/ListAttachedFilesConfigurationsRequest.cs` |
| `ListAttachedFilesConfigurationsResponse` | `src/AmazonConnect/Models/ListAttachedFilesConfigurationsResponse.cs` |
| `ListAttachedFilesConfigurationsError` | `src/AmazonConnect/Errors/ListAttachedFilesConfigurationsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateAttachedFilesConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAttachedFilesConfiguration(UpdateAttachedFilesConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `AttachmentScope`
- **Returns**: `UpdateAttachedFilesConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateAttachedFilesConfigurationResponse, UpdateAttachedFilesConfigurationError>> UpdateAttachedFilesConfigurationAsResult(UpdateAttachedFilesConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAttachedFilesConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAttachedFilesConfigurationRequest` | `src/AmazonConnect/Requests/AttachedFilesConfigurations/UpdateAttachedFilesConfigurationRequest.cs` |
| `AttachmentScopeVariantRcslei` | `src/AmazonConnect/Models/Enums/AttachmentScopeVariantRcslei.cs` |
| `AttachedFilesConfigurationsRequest` | `src/AmazonConnect/Models/AttachedFilesConfigurationsRequest.cs` |
| `UpdateAttachedFilesConfigurationResponse` | `src/AmazonConnect/Models/UpdateAttachedFilesConfigurationResponse.cs` |
| `UpdateAttachedFilesConfigurationError` | `src/AmazonConnect/Errors/UpdateAttachedFilesConfigurationError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

