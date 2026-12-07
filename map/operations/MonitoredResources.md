<!-- Generated file — do not edit; regenerated with the SDK. -->

# MonitoredResources — operations

Accessor: `client.MonitoredResources` · Source: `src/AmazonDevopsGuru/Api/MonitoredResources.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListMonitoredResources

- **Auth**: `options.Sigv4`
- **Signature**: `ListMonitoredResources(ListMonitoredResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListMonitoredResourcesResponse`
- **Error**: `ApiException<ListMonitoredResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMonitoredResourcesRequest` | `src/AmazonDevopsGuru/Requests/MonitoredResources/ListMonitoredResourcesRequest.cs` |
| `MonitoredResourcesRequest` | `src/AmazonDevopsGuru/Models/MonitoredResourcesRequest.cs` |
| `ListMonitoredResourcesResponse` | `src/AmazonDevopsGuru/Models/ListMonitoredResourcesResponse.cs` |
| `ListMonitoredResourcesError` | `src/AmazonDevopsGuru/Errors/ListMonitoredResourcesError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDevopsGuru/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

