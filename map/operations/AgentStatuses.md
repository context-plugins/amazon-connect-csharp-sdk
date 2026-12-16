<!-- Generated file — do not edit; regenerated with the SDK. -->

# AgentStatuses — operations

Accessor: `client.AgentStatuses` · Source: `src/AmazonConnect/Api/AgentStatuses.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListAgentStatuses2

- **Auth**: `options.Sigv4`
- **Signature**: `ListAgentStatuses2(ListAgentStatuses2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `AgentStatusTypes` ← `AgentStatusTypes`
- **Returns**: `ListAgentStatusResponse`
- **Result**: `Task<ApiResult<ListAgentStatusResponse, ListAgentStatuses2Error>> ListAgentStatuses2AsResult(ListAgentStatuses2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAgentStatuses2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAgentStatuses2Request` | `src/AmazonConnect/Requests/AgentStatuses/ListAgentStatuses2Request.cs` |
| `AgentStatusType` | `src/AmazonConnect/Models/Enums/AgentStatusType.cs` |
| `ListAgentStatusResponse` | `src/AmazonConnect/Models/ListAgentStatusResponse.cs` |
| `ListAgentStatuses2Error` | `src/AmazonConnect/Errors/ListAgentStatuses2Error.cs` |
| `InvalidParameterException` | `src/AmazonConnect/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonConnect/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonConnect/Models/ThrottlingException.cs` |
| `InternalServiceException` | `src/AmazonConnect/Models/InternalServiceException.cs` |

