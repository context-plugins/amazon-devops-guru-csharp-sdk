<!-- Generated file — do not edit; regenerated with the SDK. -->

# Organization — operations

Accessor: `client.Organization` · Source: `src/AmazonDevopsGuru/Api/Organization.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeOrganizationHealth

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOrganizationHealth(DescribeOrganizationHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeOrganizationHealthResponse`
- **Error**: `ApiException<DescribeOrganizationHealthError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeOrganizationHealthRequest` | `src/AmazonDevopsGuru/Requests/Organization/DescribeOrganizationHealthRequest.cs` |
| `OrganizationHealthRequest` | `src/AmazonDevopsGuru/Models/OrganizationHealthRequest.cs` |
| `DescribeOrganizationHealthResponse` | `src/AmazonDevopsGuru/Models/DescribeOrganizationHealthResponse.cs` |
| `DescribeOrganizationHealthError` | `src/AmazonDevopsGuru/Errors/DescribeOrganizationHealthError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

### DescribeOrganizationOverview

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOrganizationOverview(DescribeOrganizationOverviewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeOrganizationOverviewResponse`
- **Error**: `ApiException<DescribeOrganizationOverviewError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeOrganizationOverviewRequest` | `src/AmazonDevopsGuru/Requests/Organization/DescribeOrganizationOverviewRequest.cs` |
| `OrganizationOverviewRequest` | `src/AmazonDevopsGuru/Models/OrganizationOverviewRequest.cs` |
| `DescribeOrganizationOverviewResponse` | `src/AmazonDevopsGuru/Models/DescribeOrganizationOverviewResponse.cs` |
| `DescribeOrganizationOverviewError` | `src/AmazonDevopsGuru/Errors/DescribeOrganizationOverviewError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

### DescribeOrganizationResourceCollectionHealth

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOrganizationResourceCollectionHealth(DescribeOrganizationResourceCollectionHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeOrganizationResourceCollectionHealthResponse`
- **Error**: `ApiException<DescribeOrganizationResourceCollectionHealthError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeOrganizationResourceCollectionHealthRequest` | `src/AmazonDevopsGuru/Requests/Organization/DescribeOrganizationResourceCollectionHealthRequest.cs` |
| `OrganizationHealthResourceCollectionRequest` | `src/AmazonDevopsGuru/Models/OrganizationHealthResourceCollectionRequest.cs` |
| `DescribeOrganizationResourceCollectionHealthResponse` | `src/AmazonDevopsGuru/Models/DescribeOrganizationResourceCollectionHealthResponse.cs` |
| `DescribeOrganizationResourceCollectionHealthError` | `src/AmazonDevopsGuru/Errors/DescribeOrganizationResourceCollectionHealthError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

### ListOrganizationInsights

- **Auth**: `options.Sigv4`
- **Signature**: `ListOrganizationInsights(ListOrganizationInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListOrganizationInsightsResponse`
- **Error**: `ApiException<ListOrganizationInsightsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOrganizationInsightsRequest` | `src/AmazonDevopsGuru/Requests/Organization/ListOrganizationInsightsRequest.cs` |
| `OrganizationInsightsRequest` | `src/AmazonDevopsGuru/Models/OrganizationInsightsRequest.cs` |
| `ListOrganizationInsightsResponse` | `src/AmazonDevopsGuru/Models/ListOrganizationInsightsResponse.cs` |
| `ListOrganizationInsightsError` | `src/AmazonDevopsGuru/Errors/ListOrganizationInsightsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

### SearchOrganizationInsights

- **Auth**: `options.Sigv4`
- **Signature**: `SearchOrganizationInsights(SearchOrganizationInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchOrganizationInsightsResponse`
- **Error**: `ApiException<SearchOrganizationInsightsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchOrganizationInsightsRequest` | `src/AmazonDevopsGuru/Requests/Organization/SearchOrganizationInsightsRequest.cs` |
| `OrganizationInsightsSearchRequest` | `src/AmazonDevopsGuru/Models/OrganizationInsightsSearchRequest.cs` |
| `SearchOrganizationInsightsResponse` | `src/AmazonDevopsGuru/Models/SearchOrganizationInsightsResponse.cs` |
| `SearchOrganizationInsightsError` | `src/AmazonDevopsGuru/Errors/SearchOrganizationInsightsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

