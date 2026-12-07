<!-- Generated file — do not edit; regenerated with the SDK. -->

# Events — operations

Accessor: `client.Events` · Source: `src/AmazonDevopsGuru/Api/Events.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListEvents

- **Auth**: `options.Sigv4`
- **Signature**: `ListEvents(ListEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListEventsResponse`
- **Error**: `ApiException<ListEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventsRequest` | `src/AmazonDevopsGuru/Requests/Events/ListEventsRequest.cs` |
| `EventsRequest` | `src/AmazonDevopsGuru/Models/EventsRequest.cs` |
| `ListEventsResponse` | `src/AmazonDevopsGuru/Models/ListEventsResponse.cs` |
| `ListEventsError` | `src/AmazonDevopsGuru/Errors/ListEventsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDevopsGuru/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

