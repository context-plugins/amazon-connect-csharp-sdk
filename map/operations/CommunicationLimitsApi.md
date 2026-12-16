<!-- Generated file — do not edit; regenerated with the SDK. -->

# CommunicationLimitsApi — operations

Accessor: `client.CommunicationLimitsApi` · Source: `src/AmazonConnect/Api/CommunicationLimitsApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteCampaignCommunicationLimits

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCampaignCommunicationLimits(DeleteCampaignCommunicationLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Config`
- **Query params (wire ← C#)**: `config` ← `Config`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteCampaignCommunicationLimitsError>> DeleteCampaignCommunicationLimitsAsResult(DeleteCampaignCommunicationLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCampaignCommunicationLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCampaignCommunicationLimitsRequest` | `src/AmazonConnect/Requests/CommunicationLimitsApi/DeleteCampaignCommunicationLimitsRequest.cs` |
| `DeleteCampaignCommunicationLimitsError` | `src/AmazonConnect/Errors/DeleteCampaignCommunicationLimitsError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### GetInstanceCommunicationLimits

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetInstanceCommunicationLimits(GetInstanceCommunicationLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Returns**: `GetInstanceCommunicationLimitsResponse`
- **Result**: `Task<ApiResult<GetInstanceCommunicationLimitsResponse, GetInstanceCommunicationLimitsError>> GetInstanceCommunicationLimitsAsResult(GetInstanceCommunicationLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInstanceCommunicationLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInstanceCommunicationLimitsRequest` | `src/AmazonConnect/Requests/CommunicationLimitsApi/GetInstanceCommunicationLimitsRequest.cs` |
| `GetInstanceCommunicationLimitsResponse` | `src/AmazonConnect/Models/GetInstanceCommunicationLimitsResponse.cs` |
| `GetInstanceCommunicationLimitsError` | `src/AmazonConnect/Errors/GetInstanceCommunicationLimitsError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### PutInstanceCommunicationLimits

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutInstanceCommunicationLimits(PutInstanceCommunicationLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, PutInstanceCommunicationLimitsError>> PutInstanceCommunicationLimitsAsResult(PutInstanceCommunicationLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutInstanceCommunicationLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutInstanceCommunicationLimitsRequest` | `src/AmazonConnect/Requests/CommunicationLimitsApi/PutInstanceCommunicationLimitsRequest.cs` |
| `V2ConnectInstanceCommunicationLimitsRequest` | `src/AmazonConnect/Models/V2ConnectInstanceCommunicationLimitsRequest.cs` |
| `PutInstanceCommunicationLimitsError` | `src/AmazonConnect/Errors/PutInstanceCommunicationLimitsError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### UpdateCampaignCommunicationLimits

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCampaignCommunicationLimits(UpdateCampaignCommunicationLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateCampaignCommunicationLimitsError>> UpdateCampaignCommunicationLimitsAsResult(UpdateCampaignCommunicationLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCampaignCommunicationLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCampaignCommunicationLimitsRequest` | `src/AmazonConnect/Requests/CommunicationLimitsApi/UpdateCampaignCommunicationLimitsRequest.cs` |
| `V2CampaignsCommunicationLimitsRequest` | `src/AmazonConnect/Models/V2CampaignsCommunicationLimitsRequest.cs` |
| `UpdateCampaignCommunicationLimitsError` | `src/AmazonConnect/Errors/UpdateCampaignCommunicationLimitsError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

