<!-- Generated file — do not edit; regenerated with the SDK. -->

# Workflows — operations

Accessor: `client.Workflows` · Source: `src/AmazonConnect/Api/Workflows.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIntegrationWorkflow

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateIntegrationWorkflow(CreateIntegrationWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `CreateIntegrationWorkflowResponse`
- **Result**: `Task<ApiResult<CreateIntegrationWorkflowResponse, CreateIntegrationWorkflowError>> CreateIntegrationWorkflowAsResult(CreateIntegrationWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateIntegrationWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIntegrationWorkflowRequest` | `src/AmazonConnect/Requests/Workflows/CreateIntegrationWorkflowRequest.cs` |
| `DomainsWorkflowsIntegrationsRequest` | `src/AmazonConnect/Models/DomainsWorkflowsIntegrationsRequest.cs` |
| `CreateIntegrationWorkflowResponse` | `src/AmazonConnect/Models/CreateIntegrationWorkflowResponse.cs` |
| `CreateIntegrationWorkflowError` | `src/AmazonConnect/Errors/CreateIntegrationWorkflowError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### DeleteWorkflow

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWorkflow(DeleteWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `WorkflowId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteWorkflowError>> DeleteWorkflowAsResult(DeleteWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWorkflowRequest` | `src/AmazonConnect/Requests/Workflows/DeleteWorkflowRequest.cs` |
| `DeleteWorkflowError` | `src/AmazonConnect/Errors/DeleteWorkflowError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### GetWorkflow

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetWorkflow(GetWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `WorkflowId`
- **Returns**: `GetWorkflowResponse`
- **Result**: `Task<ApiResult<GetWorkflowResponse, GetWorkflowError>> GetWorkflowAsResult(GetWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkflowRequest` | `src/AmazonConnect/Requests/Workflows/GetWorkflowRequest.cs` |
| `GetWorkflowResponse` | `src/AmazonConnect/Models/GetWorkflowResponse.cs` |
| `GetWorkflowError` | `src/AmazonConnect/Errors/GetWorkflowError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

### ListWorkflows

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListWorkflows(ListWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `next-token` ← `NextToken`, `max-results` ← `MaxResults`
- **Returns**: `ListWorkflowsResponse`
- **Result**: `Task<ApiResult<ListWorkflowsResponse, ListWorkflowsError>> ListWorkflowsAsResult(ListWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWorkflowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWorkflowsRequest` | `src/AmazonConnect/Requests/Workflows/ListWorkflowsRequest.cs` |
| `DomainsWorkflowsRequest` | `src/AmazonConnect/Models/DomainsWorkflowsRequest.cs` |
| `ListWorkflowsResponse` | `src/AmazonConnect/Models/ListWorkflowsResponse.cs` |
| `ListWorkflowsError` | `src/AmazonConnect/Errors/ListWorkflowsError.cs` |
| `BadRequestException` | `src/AmazonConnect/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `ProfileResourceNotFoundException` | `src/AmazonConnect/Models/ProfileResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `ProfileInternalServerException` | `src/AmazonConnect/Models/ProfileInternalServerException.cs` |

