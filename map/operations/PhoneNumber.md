<!-- Generated file — do not edit; regenerated with the SDK. -->

# PhoneNumber — operations

Accessor: `client.PhoneNumber` · Source: `src/AmazonConnect/Api/PhoneNumber.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ClaimPhoneNumber

- **Auth**: `options.Sigv4`
- **Signature**: `ClaimPhoneNumber(ClaimPhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ClaimPhoneNumberResponse`
- **Result**: `Task<ApiResult<ClaimPhoneNumberResponse, ClaimPhoneNumberError>> ClaimPhoneNumberAsResult(ClaimPhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ClaimPhoneNumberError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ClaimPhoneNumberRequest` | `src/AmazonConnect/Requests/PhoneNumber/ClaimPhoneNumberRequest.cs` |
| `PhoneNumberClaimRequest` | `src/AmazonConnect/Models/PhoneNumberClaimRequest.cs` |
| `ClaimPhoneNumberResponse` | `src/AmazonConnect/Models/ClaimPhoneNumberResponse.cs` |
| `ClaimPhoneNumberError` | `src/AmazonConnect/Errors/ClaimPhoneNumberError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `IdempotencyException` | `src/AmazonConnect/Models/IdempotencyException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### DescribePhoneNumber

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePhoneNumber(DescribePhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PhoneNumberId`
- **Returns**: `DescribePhoneNumberResponse`
- **Result**: `Task<ApiResult<DescribePhoneNumberResponse, DescribePhoneNumberError>> DescribePhoneNumberAsResult(DescribePhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePhoneNumberError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePhoneNumberRequest` | `src/AmazonConnect/Requests/PhoneNumber/DescribePhoneNumberRequest.cs` |
| `DescribePhoneNumberResponse` | `src/AmazonConnect/Models/DescribePhoneNumberResponse.cs` |
| `DescribePhoneNumberError` | `src/AmazonConnect/Errors/DescribePhoneNumberError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ImportPhoneNumber

- **Auth**: `options.Sigv4`
- **Signature**: `ImportPhoneNumber(ImportPhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ImportPhoneNumberResponse`
- **Result**: `Task<ApiResult<ImportPhoneNumberResponse, ImportPhoneNumberError>> ImportPhoneNumberAsResult(ImportPhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ImportPhoneNumberError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportPhoneNumberRequest` | `src/AmazonConnect/Requests/PhoneNumber/ImportPhoneNumberRequest.cs` |
| `PhoneNumberImportRequest` | `src/AmazonConnect/Models/PhoneNumberImportRequest.cs` |
| `ImportPhoneNumberResponse` | `src/AmazonConnect/Models/ImportPhoneNumberResponse.cs` |
| `ImportPhoneNumberError` | `src/AmazonConnect/Errors/ImportPhoneNumberError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `IdempotencyException` | `src/AmazonConnect/Models/IdempotencyException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListPhoneNumbersV2

- **Auth**: `options.Sigv4`
- **Signature**: `ListPhoneNumbersV2(ListPhoneNumbersV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListPhoneNumbersV2Response`
- **Result**: `Task<ApiResult<ListPhoneNumbersV2Response, ListPhoneNumbersV2Error>> ListPhoneNumbersV2AsResult(ListPhoneNumbersV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPhoneNumbersV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPhoneNumbersV2Request` | `src/AmazonConnect/Requests/PhoneNumber/ListPhoneNumbersV2Request.cs` |
| `PhoneNumberListRequest` | `src/AmazonConnect/Models/PhoneNumberListRequest.cs` |
| `ListPhoneNumbersV2Response` | `src/AmazonConnect/Models/ListPhoneNumbersV2Response.cs` |
| `ListPhoneNumbersV2Error` | `src/AmazonConnect/Errors/ListPhoneNumbersV2Error.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ReleasePhoneNumber

- **Auth**: `options.Sigv4`
- **Signature**: `ReleasePhoneNumber(ReleasePhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PhoneNumberId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, ReleasePhoneNumberError>> ReleasePhoneNumberAsResult(ReleasePhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReleasePhoneNumberError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReleasePhoneNumberRequest` | `src/AmazonConnect/Requests/PhoneNumber/ReleasePhoneNumberRequest.cs` |
| `ReleasePhoneNumberError` | `src/AmazonConnect/Errors/ReleasePhoneNumberError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `IdempotencyException` | `src/AmazonConnect/Models/IdempotencyException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### SearchAvailablePhoneNumbers

- **Auth**: `options.Sigv4`
- **Signature**: `SearchAvailablePhoneNumbers(SearchAvailablePhoneNumbersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchAvailablePhoneNumbersResponse`
- **Result**: `Task<ApiResult<SearchAvailablePhoneNumbersResponse, SearchAvailablePhoneNumbersError>> SearchAvailablePhoneNumbersAsResult(SearchAvailablePhoneNumbersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchAvailablePhoneNumbersError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchAvailablePhoneNumbersRequest` | `src/AmazonConnect/Requests/PhoneNumber/SearchAvailablePhoneNumbersRequest.cs` |
| `PhoneNumberSearchAvailableRequest` | `src/AmazonConnect/Models/PhoneNumberSearchAvailableRequest.cs` |
| `SearchAvailablePhoneNumbersResponse` | `src/AmazonConnect/Models/SearchAvailablePhoneNumbersResponse.cs` |
| `SearchAvailablePhoneNumbersError` | `src/AmazonConnect/Errors/SearchAvailablePhoneNumbersError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdatePhoneNumber

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePhoneNumber(UpdatePhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PhoneNumberId`
- **Returns**: `UpdatePhoneNumberResponse`
- **Result**: `Task<ApiResult<UpdatePhoneNumberResponse, UpdatePhoneNumberError>> UpdatePhoneNumberAsResult(UpdatePhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePhoneNumberError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetIdempotencyException([NotNullWhen(true)] out IdempotencyException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePhoneNumberRequest` | `src/AmazonConnect/Requests/PhoneNumber/UpdatePhoneNumberRequest.cs` |
| `PhoneNumberRequest` | `src/AmazonConnect/Models/PhoneNumberRequest.cs` |
| `UpdatePhoneNumberResponse` | `src/AmazonConnect/Models/UpdatePhoneNumberResponse.cs` |
| `UpdatePhoneNumberError` | `src/AmazonConnect/Errors/UpdatePhoneNumberError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `IdempotencyException` | `src/AmazonConnect/Models/IdempotencyException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

