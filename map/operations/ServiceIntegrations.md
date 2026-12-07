<!-- Generated file — do not edit; regenerated with the SDK. -->

# ServiceIntegrations — operations

Accessor: `client.ServiceIntegrations` · Source: `src/AmazonDevopsGuru/Api/ServiceIntegrations.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeServiceIntegration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeServiceIntegration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeServiceIntegrationResponse`
- **Error**: `ApiException<DescribeServiceIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeServiceIntegrationResponse` | `src/AmazonDevopsGuru/Models/DescribeServiceIntegrationResponse.cs` |
| `DescribeServiceIntegrationError` | `src/AmazonDevopsGuru/Errors/DescribeServiceIntegrationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDevopsGuru/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

### UpdateServiceIntegration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateServiceIntegration(UpdateServiceIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateServiceIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateServiceIntegrationRequest` | `src/AmazonDevopsGuru/Requests/ServiceIntegrations/UpdateServiceIntegrationRequest.cs` |
| `ServiceIntegrationsRequest` | `src/AmazonDevopsGuru/Models/ServiceIntegrationsRequest.cs` |
| `UpdateServiceIntegrationError` | `src/AmazonDevopsGuru/Errors/UpdateServiceIntegrationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonDevopsGuru/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

