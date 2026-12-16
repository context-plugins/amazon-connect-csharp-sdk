<!-- Generated file — do not edit; regenerated with the SDK. -->

# PredefinedAttributes — operations

Accessor: `client.PredefinedAttributes` · Source: `src/AmazonConnect/Api/PredefinedAttributes.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePredefinedAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePredefinedAttribute(CreatePredefinedAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, CreatePredefinedAttributeError>> CreatePredefinedAttributeAsResult(CreatePredefinedAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePredefinedAttributeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDuplicateResourceException([NotNullWhen(true)] out DuplicateResourceException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePredefinedAttributeRequest` | `src/AmazonConnect/Requests/PredefinedAttributes/CreatePredefinedAttributeRequest.cs` |
| `PredefinedAttributesRequest` | `src/AmazonConnect/Models/PredefinedAttributesRequest.cs` |
| `CreatePredefinedAttributeError` | `src/AmazonConnect/Errors/CreatePredefinedAttributeError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `DuplicateResourceException` | `src/AmazonConnect/Models/DuplicateResourceException.cs` |
| `LimitExceededException` | `src/AmazonConnect/Models/LimitExceededException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DeletePredefinedAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePredefinedAttribute(DeletePredefinedAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `Name`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeletePredefinedAttributeError>> DeletePredefinedAttributeAsResult(DeletePredefinedAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePredefinedAttributeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePredefinedAttributeRequest` | `src/AmazonConnect/Requests/PredefinedAttributes/DeletePredefinedAttributeRequest.cs` |
| `DeletePredefinedAttributeError` | `src/AmazonConnect/Errors/DeletePredefinedAttributeError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonConnect/Models/ResourceInUseException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribePredefinedAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePredefinedAttribute(DescribePredefinedAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `Name`
- **Returns**: `DescribePredefinedAttributeResponse`
- **Result**: `Task<ApiResult<DescribePredefinedAttributeResponse, DescribePredefinedAttributeError>> DescribePredefinedAttributeAsResult(DescribePredefinedAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePredefinedAttributeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePredefinedAttributeRequest` | `src/AmazonConnect/Requests/PredefinedAttributes/DescribePredefinedAttributeRequest.cs` |
| `DescribePredefinedAttributeResponse` | `src/AmazonConnect/Models/DescribePredefinedAttributeResponse.cs` |
| `DescribePredefinedAttributeError` | `src/AmazonConnect/Errors/DescribePredefinedAttributeError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListPredefinedAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `ListPredefinedAttributes(ListPredefinedAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListPredefinedAttributesResponse`
- **Result**: `Task<ApiResult<ListPredefinedAttributesResponse, ListPredefinedAttributesError>> ListPredefinedAttributesAsResult(ListPredefinedAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPredefinedAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPredefinedAttributesRequest` | `src/AmazonConnect/Requests/PredefinedAttributes/ListPredefinedAttributesRequest.cs` |
| `ListPredefinedAttributesResponse` | `src/AmazonConnect/Models/ListPredefinedAttributesResponse.cs` |
| `ListPredefinedAttributesError` | `src/AmazonConnect/Errors/ListPredefinedAttributesError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdatePredefinedAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePredefinedAttribute(UpdatePredefinedAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `Name`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdatePredefinedAttributeError>> UpdatePredefinedAttributeAsResult(UpdatePredefinedAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePredefinedAttributeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePredefinedAttributeRequest` | `src/AmazonConnect/Requests/PredefinedAttributes/UpdatePredefinedAttributeRequest.cs` |
| `PredefinedAttributesRequestUpdatePredefinedAttribute` | `src/AmazonConnect/Models/PredefinedAttributesRequestUpdatePredefinedAttribute.cs` |
| `UpdatePredefinedAttributeError` | `src/AmazonConnect/Errors/UpdatePredefinedAttributeError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

