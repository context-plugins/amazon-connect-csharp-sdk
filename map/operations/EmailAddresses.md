<!-- Generated file — do not edit; regenerated with the SDK. -->

# EmailAddresses — operations

Accessor: `client.EmailAddresses` · Source: `src/AmazonConnect/Api/EmailAddresses.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEmailAddress

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEmailAddress(CreateEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `CreateEmailAddressResponse`
- **Result**: `Task<ApiResult<CreateEmailAddressResponse, CreateEmailAddressError>> CreateEmailAddressAsResult(CreateEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateEmailAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEmailAddressRequest` | `src/AmazonConnect/Requests/EmailAddresses/CreateEmailAddressRequest.cs` |
| `EmailAddressesRequest` | `src/AmazonConnect/Models/EmailAddressesRequest.cs` |
| `CreateEmailAddressResponse` | `src/AmazonConnect/Models/CreateEmailAddressResponse.cs` |
| `CreateEmailAddressError` | `src/AmazonConnect/Errors/CreateEmailAddressError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonConnect/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeleteEmailAddress

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEmailAddress(DeleteEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EmailAddressId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteEmailAddressError>> DeleteEmailAddressAsResult(DeleteEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteEmailAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceConflictException([NotNullWhen(true)] out ResourceConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEmailAddressRequest` | `src/AmazonConnect/Requests/EmailAddresses/DeleteEmailAddressRequest.cs` |
| `DeleteEmailAddressError` | `src/AmazonConnect/Errors/DeleteEmailAddressError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceConflictException` | `src/AmazonConnect/Models/ResourceConflictException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribeEmailAddress

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEmailAddress(DescribeEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EmailAddressId`
- **Returns**: `DescribeEmailAddressResponse`
- **Result**: `Task<ApiResult<DescribeEmailAddressResponse, DescribeEmailAddressError>> DescribeEmailAddressAsResult(DescribeEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEmailAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEmailAddressRequest` | `src/AmazonConnect/Requests/EmailAddresses/DescribeEmailAddressRequest.cs` |
| `DescribeEmailAddressResponse` | `src/AmazonConnect/Models/DescribeEmailAddressResponse.cs` |
| `DescribeEmailAddressError` | `src/AmazonConnect/Errors/DescribeEmailAddressError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListQueueEmailAddresses

- **Auth**: `options.Sigv4`
- **Signature**: `ListQueueEmailAddresses(ListQueueEmailAddressesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QueueId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListQueueEmailAddressesResponse`
- **Result**: `Task<ApiResult<ListQueueEmailAddressesResponse, ListQueueEmailAddressesError>> ListQueueEmailAddressesAsResult(ListQueueEmailAddressesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListQueueEmailAddressesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQueueEmailAddressesRequest` | `src/AmazonConnect/Requests/EmailAddresses/ListQueueEmailAddressesRequest.cs` |
| `ListQueueEmailAddressesResponse` | `src/AmazonConnect/Models/ListQueueEmailAddressesResponse.cs` |
| `ListQueueEmailAddressesError` | `src/AmazonConnect/Errors/ListQueueEmailAddressesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateEmailAddressMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEmailAddressMetadata(UpdateEmailAddressMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `EmailAddressId`
- **Returns**: `UpdateEmailAddressMetadataResponse`
- **Result**: `Task<ApiResult<UpdateEmailAddressMetadataResponse, UpdateEmailAddressMetadataError>> UpdateEmailAddressMetadataAsResult(UpdateEmailAddressMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateEmailAddressMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEmailAddressMetadataRequest` | `src/AmazonConnect/Requests/EmailAddresses/UpdateEmailAddressMetadataRequest.cs` |
| `EmailAddressesRequestUpdateEmailAddressMetadata` | `src/AmazonConnect/Models/EmailAddressesRequestUpdateEmailAddressMetadata.cs` |
| `UpdateEmailAddressMetadataResponse` | `src/AmazonConnect/Models/UpdateEmailAddressMetadataResponse.cs` |
| `UpdateEmailAddressMetadataError` | `src/AmazonConnect/Errors/UpdateEmailAddressMetadataError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `IdempotencyException` | `src/AmazonConnect/Models/IdempotencyException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

