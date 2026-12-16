<!-- Generated file — do not edit; regenerated with the SDK. -->

# Association — operations

Accessor: `client.Association` · Source: `src/AmazonConnect/Api/Association.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateAnalyticsDataSet

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateAnalyticsDataSet(AssociateAnalyticsDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `AssociateAnalyticsDataSetResponse`
- **Result**: `Task<ApiResult<AssociateAnalyticsDataSetResponse, AssociateAnalyticsDataSetError>> AssociateAnalyticsDataSetAsResult(AssociateAnalyticsDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateAnalyticsDataSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateAnalyticsDataSetRequest` | `src/AmazonConnect/Requests/Association/AssociateAnalyticsDataSetRequest.cs` |
| `AnalyticsDataInstanceAssociationRequest` | `src/AmazonConnect/Models/AnalyticsDataInstanceAssociationRequest.cs` |
| `AssociateAnalyticsDataSetResponse` | `src/AmazonConnect/Models/AssociateAnalyticsDataSetResponse.cs` |
| `AssociateAnalyticsDataSetError` | `src/AmazonConnect/Errors/AssociateAnalyticsDataSetError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### BatchAssociateAnalyticsDataSet

- **Auth**: `options.Sigv4`
- **Signature**: `BatchAssociateAnalyticsDataSet(BatchAssociateAnalyticsDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `BatchAssociateAnalyticsDataSetResponse`
- **Result**: `Task<ApiResult<BatchAssociateAnalyticsDataSetResponse, BatchAssociateAnalyticsDataSetError>> BatchAssociateAnalyticsDataSetAsResult(BatchAssociateAnalyticsDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchAssociateAnalyticsDataSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchAssociateAnalyticsDataSetRequest` | `src/AmazonConnect/Requests/Association/BatchAssociateAnalyticsDataSetRequest.cs` |
| `AnalyticsDataInstanceAssociationsRequest` | `src/AmazonConnect/Models/AnalyticsDataInstanceAssociationsRequest.cs` |
| `BatchAssociateAnalyticsDataSetResponse` | `src/AmazonConnect/Models/BatchAssociateAnalyticsDataSetResponse.cs` |
| `BatchAssociateAnalyticsDataSetError` | `src/AmazonConnect/Errors/BatchAssociateAnalyticsDataSetError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### BatchDisassociateAnalyticsDataSet

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDisassociateAnalyticsDataSet(BatchDisassociateAnalyticsDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `BatchDisassociateAnalyticsDataSetResponse`
- **Result**: `Task<ApiResult<BatchDisassociateAnalyticsDataSetResponse, BatchDisassociateAnalyticsDataSetError>> BatchDisassociateAnalyticsDataSetAsResult(BatchDisassociateAnalyticsDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDisassociateAnalyticsDataSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDisassociateAnalyticsDataSetRequest` | `src/AmazonConnect/Requests/Association/BatchDisassociateAnalyticsDataSetRequest.cs` |
| `AnalyticsDataInstanceAssociationsRequestBatchDisassociateAnalyticsDataSet` | `src/AmazonConnect/Models/AnalyticsDataInstanceAssociationsRequestBatchDisassociateAnalyticsDataSet.cs` |
| `BatchDisassociateAnalyticsDataSetResponse` | `src/AmazonConnect/Models/BatchDisassociateAnalyticsDataSetResponse.cs` |
| `BatchDisassociateAnalyticsDataSetError` | `src/AmazonConnect/Errors/BatchDisassociateAnalyticsDataSetError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### CreateDataIntegrationAssociation

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataIntegrationAssociation(CreateDataIntegrationAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataIntegrationIdentifier`
- **Returns**: `CreateDataIntegrationAssociationResponse`
- **Result**: `Task<ApiResult<CreateDataIntegrationAssociationResponse, CreateDataIntegrationAssociationError>> CreateDataIntegrationAssociationAsResult(CreateDataIntegrationAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDataIntegrationAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value)` [404] · `TryGetResourceQuotaExceededException([NotNullWhen(true)] out ResourceQuotaExceededException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataIntegrationAssociationRequest` | `src/AmazonConnect/Requests/Association/CreateDataIntegrationAssociationRequest.cs` |
| `DataIntegrationsAssociationsRequest` | `src/AmazonConnect/Models/DataIntegrationsAssociationsRequest.cs` |
| `CreateDataIntegrationAssociationResponse` | `src/AmazonConnect/Models/CreateDataIntegrationAssociationResponse.cs` |
| `CreateDataIntegrationAssociationError` | `src/AmazonConnect/Errors/CreateDataIntegrationAssociationError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `AppIntegrationsResourceNotFoundException` | `src/AmazonConnect/Models/AppIntegrationsResourceNotFoundException.cs` |
| `ResourceQuotaExceededException` | `src/AmazonConnect/Models/ResourceQuotaExceededException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### DisassociateAnalyticsDataSet

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateAnalyticsDataSet(DisassociateAnalyticsDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisassociateAnalyticsDataSetError>> DisassociateAnalyticsDataSetAsResult(DisassociateAnalyticsDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateAnalyticsDataSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateAnalyticsDataSetRequest` | `src/AmazonConnect/Requests/Association/DisassociateAnalyticsDataSetRequest.cs` |
| `AnalyticsDataInstanceAssociationRequestDisassociateAnalyticsDataSet` | `src/AmazonConnect/Models/AnalyticsDataInstanceAssociationRequestDisassociateAnalyticsDataSet.cs` |
| `DisassociateAnalyticsDataSetError` | `src/AmazonConnect/Errors/DisassociateAnalyticsDataSetError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListAnalyticsDataAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListAnalyticsDataAssociations(ListAnalyticsDataAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `DataSetId` ← `DataSetId`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAnalyticsDataAssociationsResponse`
- **Result**: `Task<ApiResult<ListAnalyticsDataAssociationsResponse, ListAnalyticsDataAssociationsError>> ListAnalyticsDataAssociationsAsResult(ListAnalyticsDataAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAnalyticsDataAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAnalyticsDataAssociationsRequest` | `src/AmazonConnect/Requests/Association/ListAnalyticsDataAssociationsRequest.cs` |
| `ListAnalyticsDataAssociationsResponse` | `src/AmazonConnect/Models/ListAnalyticsDataAssociationsResponse.cs` |
| `ListAnalyticsDataAssociationsError` | `src/AmazonConnect/Errors/ListAnalyticsDataAssociationsError.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

### ListApplicationAssociations

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListApplicationAssociations(ListApplicationAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListApplicationAssociationsResponse`
- **Result**: `Task<ApiResult<ListApplicationAssociationsResponse, ListApplicationAssociationsError>> ListApplicationAssociationsAsResult(ListApplicationAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListApplicationAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationAssociationsRequest` | `src/AmazonConnect/Requests/Association/ListApplicationAssociationsRequest.cs` |
| `ListApplicationAssociationsResponse` | `src/AmazonConnect/Models/ListApplicationAssociationsResponse.cs` |
| `ListApplicationAssociationsError` | `src/AmazonConnect/Errors/ListApplicationAssociationsError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `AppIntegrationsResourceNotFoundException` | `src/AmazonConnect/Models/AppIntegrationsResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### ListDataIntegrationAssociations

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDataIntegrationAssociations(ListDataIntegrationAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataIntegrationIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDataIntegrationAssociationsResponse`
- **Result**: `Task<ApiResult<ListDataIntegrationAssociationsResponse, ListDataIntegrationAssociationsError>> ListDataIntegrationAssociationsAsResult(ListDataIntegrationAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataIntegrationAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataIntegrationAssociationsRequest` | `src/AmazonConnect/Requests/Association/ListDataIntegrationAssociationsRequest.cs` |
| `ListDataIntegrationAssociationsResponse` | `src/AmazonConnect/Models/ListDataIntegrationAssociationsResponse.cs` |
| `ListDataIntegrationAssociationsError` | `src/AmazonConnect/Errors/ListDataIntegrationAssociationsError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `AppIntegrationsResourceNotFoundException` | `src/AmazonConnect/Models/AppIntegrationsResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### ListEventIntegrationAssociations

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListEventIntegrationAssociations(ListEventIntegrationAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventIntegrationName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListEventIntegrationAssociationsResponse`
- **Result**: `Task<ApiResult<ListEventIntegrationAssociationsResponse, ListEventIntegrationAssociationsError>> ListEventIntegrationAssociationsAsResult(ListEventIntegrationAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEventIntegrationAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventIntegrationAssociationsRequest` | `src/AmazonConnect/Requests/Association/ListEventIntegrationAssociationsRequest.cs` |
| `ListEventIntegrationAssociationsResponse` | `src/AmazonConnect/Models/ListEventIntegrationAssociationsResponse.cs` |
| `ListEventIntegrationAssociationsError` | `src/AmazonConnect/Errors/ListEventIntegrationAssociationsError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `AppIntegrationsResourceNotFoundException` | `src/AmazonConnect/Models/AppIntegrationsResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

### UpdateDataIntegrationAssociation

- **Server group**: `DefaultAmazonConnectServiceApplicationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDataIntegrationAssociation(UpdateDataIntegrationAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataIntegrationIdentifier`, `DataIntegrationAssociationIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateDataIntegrationAssociationError>> UpdateDataIntegrationAssociationAsResult(UpdateDataIntegrationAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDataIntegrationAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAppIntegrationsInvalidRequestException([NotNullWhen(true)] out AppIntegrationsInvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetAppIntegrationsResourceNotFoundException([NotNullWhen(true)] out AppIntegrationsResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceError([NotNullWhen(true)] out InternalServiceError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDataIntegrationAssociationRequest` | `src/AmazonConnect/Requests/Association/UpdateDataIntegrationAssociationRequest.cs` |
| `DataIntegrationsAssociationsRequestUpdateDataIntegrationAssociation` | `src/AmazonConnect/Models/DataIntegrationsAssociationsRequestUpdateDataIntegrationAssociation.cs` |
| `UpdateDataIntegrationAssociationError` | `src/AmazonConnect/Errors/UpdateDataIntegrationAssociationError.cs` |
| `AppIntegrationsInvalidRequestException` | `src/AmazonConnect/Models/AppIntegrationsInvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonConnect/Models/AccessDeniedException.cs` |
| `AppIntegrationsResourceNotFoundException` | `src/AmazonConnect/Models/AppIntegrationsResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceError` | `src/AmazonConnect/Models/InternalServiceError.cs` |

