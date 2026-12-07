<!-- Generated file — do not edit; regenerated with the SDK. -->

# ListLogAnomalies — operations

Accessor: `client.ListLogAnomalies` · Source: `src/AmazonDevopsGuru/Api/ListLogAnomalies.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListAnomalousLogGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListAnomalousLogGroups(ListAnomalousLogGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListAnomalousLogGroupsResponse`
- **Error**: `ApiException<ListAnomalousLogGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAnomalousLogGroupsRequest` | `src/AmazonDevopsGuru/Requests/ListLogAnomalies/ListAnomalousLogGroupsRequest.cs` |
| `ListLogAnomaliesRequest` | `src/AmazonDevopsGuru/Models/ListLogAnomaliesRequest.cs` |
| `ListAnomalousLogGroupsResponse` | `src/AmazonDevopsGuru/Models/ListAnomalousLogGroupsResponse.cs` |
| `ListAnomalousLogGroupsError` | `src/AmazonDevopsGuru/Errors/ListAnomalousLogGroupsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDevopsGuru/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

