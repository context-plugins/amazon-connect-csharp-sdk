<!-- Generated file — do not edit; regenerated with the SDK. -->

# Integrations — operations

Accessor: `client.Integrations` · Source: `src/AmazonConnect/Api/Integrations.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteConnectInstanceIntegration

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConnectInstanceIntegration(DeleteConnectInstanceIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteConnectInstanceIntegrationError>> DeleteConnectInstanceIntegrationAsResult(DeleteConnectInstanceIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteConnectInstanceIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectInstanceIntegrationRequest` | `src/AmazonConnect/Requests/Integrations/DeleteConnectInstanceIntegrationRequest.cs` |
| `V2ConnectInstanceIntegrationsDeleteRequest` | `src/AmazonConnect/Models/V2ConnectInstanceIntegrationsDeleteRequest.cs` |
| `DeleteConnectInstanceIntegrationError` | `src/AmazonConnect/Errors/DeleteConnectInstanceIntegrationError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### DeleteIntegration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIntegration(DeleteIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DeleteIntegrationResponse`
- **Result**: `Task<ApiResult<DeleteIntegrationResponse, DeleteIntegrationError>> DeleteIntegrationAsResult(DeleteIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIntegrationRequest` | `src/AmazonConnect/Requests/Integrations/DeleteIntegrationRequest.cs` |
| `DomainsIntegrationsDeleteRequest` | `src/AmazonConnect/Models/DomainsIntegrationsDeleteRequest.cs` |
| `DeleteIntegrationResponse` | `src/AmazonConnect/Models/DeleteIntegrationResponse.cs` |
| `DeleteIntegrationError` | `src/AmazonConnect/Errors/DeleteIntegrationError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetIntegration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetIntegration(GetIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `GetIntegrationResponse`
- **Result**: `Task<ApiResult<GetIntegrationResponse, GetIntegrationError>> GetIntegrationAsResult(GetIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIntegrationRequest` | `src/AmazonConnect/Requests/Integrations/GetIntegrationRequest.cs` |
| `DomainsIntegrationsRequest` | `src/AmazonConnect/Models/DomainsIntegrationsRequest.cs` |
| `GetIntegrationResponse` | `src/AmazonConnect/Models/GetIntegrationResponse.cs` |
| `GetIntegrationError` | `src/AmazonConnect/Errors/GetIntegrationError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListAccountIntegrations

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAccountIntegrations(ListAccountIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`, `include-hidden` ← `IncludeHidden`
- **Returns**: `ListAccountIntegrationsResponse`
- **Result**: `Task<ApiResult<ListAccountIntegrationsResponse, ListAccountIntegrationsError>> ListAccountIntegrationsAsResult(ListAccountIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccountIntegrationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountIntegrationsRequest` | `src/AmazonConnect/Requests/Integrations/ListAccountIntegrationsRequest.cs` |
| `IntegrationsRequest` | `src/AmazonConnect/Models/IntegrationsRequest.cs` |
| `ListAccountIntegrationsResponse` | `src/AmazonConnect/Models/ListAccountIntegrationsResponse.cs` |
| `ListAccountIntegrationsError` | `src/AmazonConnect/Errors/ListAccountIntegrationsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListConnectInstanceIntegrations

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListConnectInstanceIntegrations(ListConnectInstanceIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListConnectInstanceIntegrationsResponse`
- **Result**: `Task<ApiResult<ListConnectInstanceIntegrationsResponse, ListConnectInstanceIntegrationsError>> ListConnectInstanceIntegrationsAsResult(ListConnectInstanceIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConnectInstanceIntegrationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectInstanceIntegrationsRequest` | `src/AmazonConnect/Requests/Integrations/ListConnectInstanceIntegrationsRequest.cs` |
| `ListConnectInstanceIntegrationsResponse` | `src/AmazonConnect/Models/ListConnectInstanceIntegrationsResponse.cs` |
| `ListConnectInstanceIntegrationsError` | `src/AmazonConnect/Errors/ListConnectInstanceIntegrationsError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### ListIntegrations

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListIntegrations(ListIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`, `include-hidden` ← `IncludeHidden`
- **Returns**: `ListIntegrationsResponse`
- **Result**: `Task<ApiResult<ListIntegrationsResponse, ListIntegrationsError>> ListIntegrationsAsResult(ListIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIntegrationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIntegrationsRequest` | `src/AmazonConnect/Requests/Integrations/ListIntegrationsRequest.cs` |
| `ListIntegrationsResponse` | `src/AmazonConnect/Models/ListIntegrationsResponse.cs` |
| `ListIntegrationsError` | `src/AmazonConnect/Errors/ListIntegrationsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### PutConnectInstanceIntegration

- **Server group**: `DefaultAmazonConnectServiceCampaignsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutConnectInstanceIntegration(PutConnectInstanceIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectInstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, PutConnectInstanceIntegrationError>> PutConnectInstanceIntegrationAsResult(PutConnectInstanceIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutConnectInstanceIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectCampaignsValidationException([NotNullWhen(true)] out ConnectCampaignsValidationException? value)` [400] · `TryGetConnectCampaignsAccessDeniedException([NotNullWhen(true)] out ConnectCampaignsAccessDeniedException? value)` [403] · `TryGetConnectCampaignsResourceNotFoundException([NotNullWhen(true)] out ConnectCampaignsResourceNotFoundException? value)` [404] · `TryGetConnectCampaignsConflictException([NotNullWhen(true)] out ConnectCampaignsConflictException? value)` [409] · `TryGetConnectCampaignsThrottlingException([NotNullWhen(true)] out ConnectCampaignsThrottlingException? value)` [429] · `TryGetConnectCampaignsInternalServerException([NotNullWhen(true)] out ConnectCampaignsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutConnectInstanceIntegrationRequest` | `src/AmazonConnect/Requests/Integrations/PutConnectInstanceIntegrationRequest.cs` |
| `V2ConnectInstanceIntegrationsRequest` | `src/AmazonConnect/Models/V2ConnectInstanceIntegrationsRequest.cs` |
| `PutConnectInstanceIntegrationError` | `src/AmazonConnect/Errors/PutConnectInstanceIntegrationError.cs` |
| `ConnectCampaignsValidationException` | `src/AmazonConnect/Models/ConnectCampaignsValidationException.cs` |
| `ConnectCampaignsAccessDeniedException` | `src/AmazonConnect/Models/ConnectCampaignsAccessDeniedException.cs` |
| `ConnectCampaignsResourceNotFoundException` | `src/AmazonConnect/Models/ConnectCampaignsResourceNotFoundException.cs` |
| `ConnectCampaignsConflictException` | `src/AmazonConnect/Models/ConnectCampaignsConflictException.cs` |
| `ConnectCampaignsThrottlingException` | `src/AmazonConnect/Models/ConnectCampaignsThrottlingException.cs` |
| `ConnectCampaignsInternalServerException` | `src/AmazonConnect/Models/ConnectCampaignsInternalServerException.cs` |

### PutIntegration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `PutIntegration(PutIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `PutIntegrationResponse`
- **Result**: `Task<ApiResult<PutIntegrationResponse, PutIntegrationError>> PutIntegrationAsResult(PutIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutIntegrationRequest` | `src/AmazonConnect/Requests/Integrations/PutIntegrationRequest.cs` |
| `DomainsIntegrationsRequestPutIntegration` | `src/AmazonConnect/Models/DomainsIntegrationsRequestPutIntegration.cs` |
| `PutIntegrationResponse` | `src/AmazonConnect/Models/PutIntegrationResponse.cs` |
| `PutIntegrationError` | `src/AmazonConnect/Errors/PutIntegrationError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

