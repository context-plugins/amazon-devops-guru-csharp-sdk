<!-- Generated file — do not edit; regenerated with the SDK. -->

# FeedbackApi — operations

Accessor: `client.FeedbackApi` · Source: `src/AmazonDevopsGuru/Api/FeedbackApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeFeedback

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFeedback(DescribeFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeFeedbackResponse`
- **Error**: `ApiException<DescribeFeedbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFeedbackRequest` | `src/AmazonDevopsGuru/Requests/FeedbackApi/DescribeFeedbackRequest.cs` |
| `FeedbackRequest` | `src/AmazonDevopsGuru/Models/FeedbackRequest.cs` |
| `DescribeFeedbackResponse` | `src/AmazonDevopsGuru/Models/DescribeFeedbackResponse.cs` |
| `DescribeFeedbackError` | `src/AmazonDevopsGuru/Errors/DescribeFeedbackError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDevopsGuru/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

### PutFeedback

- **Auth**: `options.Sigv4`
- **Signature**: `PutFeedback(PutFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<PutFeedbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutFeedbackRequest` | `src/AmazonDevopsGuru/Requests/FeedbackApi/PutFeedbackRequest.cs` |
| `DescribeFeedbackResponse` | `src/AmazonDevopsGuru/Models/DescribeFeedbackResponse.cs` |
| `PutFeedbackError` | `src/AmazonDevopsGuru/Errors/PutFeedbackError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDevopsGuru/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDevopsGuru/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

