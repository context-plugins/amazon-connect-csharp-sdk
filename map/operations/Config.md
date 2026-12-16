<!-- Generated file — do not edit; regenerated with the SDK. -->

# Config — operations

Accessor: `client.Config` · Source: `src/AmazonConnect/Api/Config.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteConnectInstanceConfig

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConnectInstanceConfig(DeleteConnectInstanceConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteConnectInstanceConfigError>> DeleteConnectInstanceConfigAsResult(DeleteConnectInstanceConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteConnectInstanceConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetInvalidStateException([NotNullWhen(true)] out InvalidStateException? value)` [409] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectInstanceConfigRequest` | `src/AmazonConnect/Requests/Config/DeleteConnectInstanceConfigRequest.cs` |
| `DeleteConnectInstanceConfigError` | `src/AmazonConnect/Errors/DeleteConnectInstanceConfigError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `InvalidStateException` | `src/AmazonConnect/Models/InvalidStateException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### DeleteConnectInstanceConfigAmazonConnectServiceConfigApi

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConnectInstanceConfigAmazonConnectServiceConfigApi(DeleteConnectInstanceConfigAmazonConnectServiceConfigApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Query params (wire ← C#)**: `campaignDeletionPolicy` ← `CampaignDeletionPolicy`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError>> DeleteConnectInstanceConfigAmazonConnectServiceConfigApiAsResult(DeleteConnectInstanceConfigAmazonConnectServiceConfigApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetInvalidStateException([NotNullWhen(true)] out InvalidStateException? value)` [409] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectInstanceConfigAmazonConnectServiceConfigApiRequest` | `src/AmazonConnect/Requests/Config/DeleteConnectInstanceConfigAmazonConnectServiceConfigApiRequest.cs` |
| `DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError` | `src/AmazonConnect/Errors/DeleteConnectInstanceConfigAmazonConnectServiceConfigApiError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `InvalidStateException` | `src/AmazonConnect/Models/InvalidStateException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### GetConnectInstanceConfig

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetConnectInstanceConfig(GetConnectInstanceConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Returns**: `GetConnectInstanceConfigResponse`
- **Result**: `Task<ApiResult<GetConnectInstanceConfigResponse, GetConnectInstanceConfigError>> GetConnectInstanceConfigAsResult(GetConnectInstanceConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetConnectInstanceConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConnectInstanceConfigRequest` | `src/AmazonConnect/Requests/Config/GetConnectInstanceConfigRequest.cs` |
| `GetConnectInstanceConfigResponse` | `src/AmazonConnect/Models/GetConnectInstanceConfigResponse.cs` |
| `GetConnectInstanceConfigError` | `src/AmazonConnect/Errors/GetConnectInstanceConfigError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### GetConnectInstanceConfig1

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetConnectInstanceConfig1(GetConnectInstanceConfig1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Returns**: `GetConnectInstanceConfigResponse`
- **Result**: `Task<ApiResult<GetConnectInstanceConfigResponse, GetConnectInstanceConfig1Error>> GetConnectInstanceConfig1AsResult(GetConnectInstanceConfig1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetConnectInstanceConfig1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConnectInstanceConfig1Request` | `src/AmazonConnect/Requests/Config/GetConnectInstanceConfig1Request.cs` |
| `GetConnectInstanceConfigResponse` | `src/AmazonConnect/Models/GetConnectInstanceConfigResponse.cs` |
| `GetConnectInstanceConfig1Error` | `src/AmazonConnect/Errors/GetConnectInstanceConfig1Error.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### UpdateQuickConnectConfig

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateQuickConnectConfig(UpdateQuickConnectConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`, `QuickConnectId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateQuickConnectConfigError>> UpdateQuickConnectConfigAsResult(UpdateQuickConnectConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateQuickConnectConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateQuickConnectConfigRequest` | `src/AmazonConnect/Requests/Config/UpdateQuickConnectConfigRequest.cs` |
| `QuickConnectsConfigRequest` | `src/AmazonConnect/Models/QuickConnectsConfigRequest.cs` |
| `UpdateQuickConnectConfigError` | `src/AmazonConnect/Errors/UpdateQuickConnectConfigError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### UpdateUserConfig

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserConfig(UpdateUserConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`, `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateUserConfigError>> UpdateUserConfigAsResult(UpdateUserConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateUserConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConditionalOperationFailedException([NotNullWhen(true)] out ConditionalOperationFailedException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserConfigRequest` | `src/AmazonConnect/Requests/Config/UpdateUserConfigRequest.cs` |
| `UsersConfigRequest` | `src/AmazonConnect/Models/UsersConfigRequest.cs` |
| `UpdateUserConfigError` | `src/AmazonConnect/Errors/UpdateUserConfigError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ConditionalOperationFailedException` | `src/AmazonConnect/Models/ConditionalOperationFailedException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

