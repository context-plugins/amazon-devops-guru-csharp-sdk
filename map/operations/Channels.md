<!-- Generated file — do not edit; regenerated with the SDK. -->

# Channels — operations

Accessor: `client.Channels` · Source: `src/AmazonDevopsGuru/Api/Channels.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddNotificationChannel

- **Auth**: `options.Sigv4`
- **Signature**: `AddNotificationChannel(AddNotificationChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AddNotificationChannelResponse`
- **Error**: `ApiException<AddNotificationChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddNotificationChannelRequest` | `src/AmazonDevopsGuru/Requests/Channels/AddNotificationChannelRequest.cs` |
| `ChannelsRequest` | `src/AmazonDevopsGuru/Models/ChannelsRequest.cs` |
| `AddNotificationChannelResponse` | `src/AmazonDevopsGuru/Models/AddNotificationChannelResponse.cs` |
| `AddNotificationChannelError` | `src/AmazonDevopsGuru/Errors/AddNotificationChannelError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDevopsGuru/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDevopsGuru/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDevopsGuru/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

### ListNotificationChannels

- **Auth**: `options.Sigv4`
- **Signature**: `ListNotificationChannels(ListNotificationChannelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListNotificationChannelsResponse`
- **Error**: `ApiException<ListNotificationChannelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNotificationChannelsRequest` | `src/AmazonDevopsGuru/Requests/Channels/ListNotificationChannelsRequest.cs` |
| `ChannelsRequestListNotificationChannels` | `src/AmazonDevopsGuru/Models/ChannelsRequestListNotificationChannels.cs` |
| `ListNotificationChannelsResponse` | `src/AmazonDevopsGuru/Models/ListNotificationChannelsResponse.cs` |
| `ListNotificationChannelsError` | `src/AmazonDevopsGuru/Errors/ListNotificationChannelsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

### RemoveNotificationChannel

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveNotificationChannel(RemoveNotificationChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RemoveNotificationChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveNotificationChannelRequest` | `src/AmazonDevopsGuru/Requests/Channels/RemoveNotificationChannelRequest.cs` |
| `RemoveNotificationChannelError` | `src/AmazonDevopsGuru/Errors/RemoveNotificationChannelError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDevopsGuru/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDevopsGuru/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

