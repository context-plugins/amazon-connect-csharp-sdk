<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonConnect/Api/Tags.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ListTagsForResourceResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonConnect/Requests/Tags/ListTagsForResourceOperationRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonConnect/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonConnect/Errors/ListTagsForResourceError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListTagsForResource1

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource1(ListTagsForResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `ConnectCampaignsListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ConnectCampaignsListTagsForResourceResponse, ListTagsForResource1Error>> ListTagsForResource1AsResult(ListTagsForResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResource1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResource1Request` | `src/AmazonConnect/Requests/Tags/ListTagsForResource1Request.cs` |
| `ConnectCampaignsListTagsForResourceResponse` | `src/AmazonConnect/Models/ConnectCampaignsListTagsForResourceResponse.cs` |
| `ListTagsForResource1Error` | `src/AmazonConnect/Errors/ListTagsForResource1Error.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### ListTagsForResourceAmazonConnectServiceTagsApi

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResourceAmazonConnectServiceTagsApi(ListTagsForResourceAmazonConnectServiceTagsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `CasesListTagsForResourceResponse`
- **Result**: `Task<ApiResult<CasesListTagsForResourceResponse, ListTagsForResourceAmazonConnectServiceTagsApiError>> ListTagsForResourceAmazonConnectServiceTagsApiAsResult(ListTagsForResourceAmazonConnectServiceTagsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceAmazonConnectServiceTagsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceAmazonConnectServiceTagsApiRequest` | `src/AmazonConnect/Requests/Tags/ListTagsForResourceAmazonConnectServiceTagsApiRequest.cs` |
| `CasesListTagsForResourceResponse` | `src/AmazonConnect/Models/CasesListTagsForResourceResponse.cs` |
| `ListTagsForResourceAmazonConnectServiceTagsApiError` | `src/AmazonConnect/Errors/ListTagsForResourceAmazonConnectServiceTagsApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### ListTagsForResourceAmazonConnectServiceTagsApiPost

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResourceAmazonConnectServiceTagsApiPost(ListTagsForResourceAmazonConnectServiceTagsApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResourceAmazonConnectServiceTagsApiPostError>> ListTagsForResourceAmazonConnectServiceTagsApiPostAsResult(ListTagsForResourceAmazonConnectServiceTagsApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceAmazonConnectServiceTagsApiPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceAmazonConnectServiceTagsApiPostRequest` | `src/AmazonConnect/Requests/Tags/ListTagsForResourceAmazonConnectServiceTagsApiPostRequest.cs` |
| `XAmzTargetAmazonConnectServiceTagsApi` | `src/AmazonConnect/Models/Enums/XAmzTargetAmazonConnectServiceTagsApi.cs` |
| `ListTagsForResourceAmazonConnectServiceTagsApiPostError` | `src/AmazonConnect/Errors/ListTagsForResourceAmazonConnectServiceTagsApiPostError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonConnect/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonConnect/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonConnect/Errors/TagResourceError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### TagResource1

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResource1(TagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, TagResource1Error>> TagResource1AsResult(TagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResource1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResource1Request` | `src/AmazonConnect/Requests/Tags/TagResource1Request.cs` |
| `V2TagsRequest` | `src/AmazonConnect/Models/V2TagsRequest.cs` |
| `TagResource1Error` | `src/AmazonConnect/Errors/TagResource1Error.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### TagResourceAmazonConnectServiceTagsApi

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResourceAmazonConnectServiceTagsApi(TagResourceAmazonConnectServiceTagsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, TagResourceAmazonConnectServiceTagsApiError>> TagResourceAmazonConnectServiceTagsApiAsResult(TagResourceAmazonConnectServiceTagsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceAmazonConnectServiceTagsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceAmazonConnectServiceTagsApiRequest` | `src/AmazonConnect/Requests/Tags/TagResourceAmazonConnectServiceTagsApiRequest.cs` |
| `TagsRequestTagResource` | `src/AmazonConnect/Models/TagsRequestTagResource.cs` |
| `TagResourceAmazonConnectServiceTagsApiError` | `src/AmazonConnect/Errors/TagResourceAmazonConnectServiceTagsApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonConnect/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonConnect/Errors/UntagResourceError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UntagResource1

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource1(UntagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UntagResource1Error>> UntagResource1AsResult(UntagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResource1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResource1Request` | `src/AmazonConnect/Requests/Tags/UntagResource1Request.cs` |
| `UntagResource1Error` | `src/AmazonConnect/Errors/UntagResource1Error.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### UntagResourceAmazonConnectServiceTagsApi

- **Server group**: `DefaultAmazonConnectServiceCaseRulesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResourceAmazonConnectServiceTagsApi(UntagResourceAmazonConnectServiceTagsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UntagResourceAmazonConnectServiceTagsApiError>> UntagResourceAmazonConnectServiceTagsApiAsResult(UntagResourceAmazonConnectServiceTagsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceAmazonConnectServiceTagsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetCasesAccessDeniedException([NotNullWhen(true)] out CasesAccessDeniedException? value)` [403] · `TryGetCasesResourceNotFoundException([NotNullWhen(true)] out CasesResourceNotFoundException? value)` [404] · `TryGetCasesThrottlingException([NotNullWhen(true)] out CasesThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceAmazonConnectServiceTagsApiRequest` | `src/AmazonConnect/Requests/Tags/UntagResourceAmazonConnectServiceTagsApiRequest.cs` |
| `UntagResourceAmazonConnectServiceTagsApiError` | `src/AmazonConnect/Errors/UntagResourceAmazonConnectServiceTagsApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonConnect/Models/ValidationExceptionModel.cs` |
| `CasesAccessDeniedException` | `src/AmazonConnect/Models/CasesAccessDeniedException.cs` |
| `CasesResourceNotFoundException` | `src/AmazonConnect/Models/CasesResourceNotFoundException.cs` |
| `CasesThrottlingException` | `src/AmazonConnect/Models/CasesThrottlingException.cs` |
| `InternalServerException` | `src/AmazonConnect/Models/InternalServerException.cs` |

