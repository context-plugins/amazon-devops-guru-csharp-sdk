<!-- Generated file — do not edit; regenerated with the SDK. -->

# Anomalies — operations

Accessor: `client.Anomalies` · Source: `src/AmazonDevopsGuru/Api/Anomalies.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeAnomaly

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAnomaly(DescribeAnomalyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `AccountId` ← `AccountId`
- **Returns**: `DescribeAnomalyResponse`
- **Error**: `ApiException<DescribeAnomalyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAnomalyRequest` | `src/AmazonDevopsGuru/Requests/Anomalies/DescribeAnomalyRequest.cs` |
| `DescribeAnomalyResponse` | `src/AmazonDevopsGuru/Models/DescribeAnomalyResponse.cs` |
| `DescribeAnomalyError` | `src/AmazonDevopsGuru/Errors/DescribeAnomalyError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDevopsGuru/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

### ListAnomaliesForInsight

- **Auth**: `options.Sigv4`
- **Signature**: `ListAnomaliesForInsight(ListAnomaliesForInsightRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InsightId`
- **Returns**: `ListAnomaliesForInsightResponse`
- **Error**: `ApiException<ListAnomaliesForInsightError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAnomaliesForInsightRequest` | `src/AmazonDevopsGuru/Requests/Anomalies/ListAnomaliesForInsightRequest.cs` |
| `AnomaliesInsightRequest` | `src/AmazonDevopsGuru/Models/AnomaliesInsightRequest.cs` |
| `ListAnomaliesForInsightResponse` | `src/AmazonDevopsGuru/Models/ListAnomaliesForInsightResponse.cs` |
| `ListAnomaliesForInsightError` | `src/AmazonDevopsGuru/Errors/ListAnomaliesForInsightError.cs` |
| `ValidationExceptionModel` | `src/AmazonDevopsGuru/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDevopsGuru/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDevopsGuru/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDevopsGuru/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDevopsGuru/Models/InternalServerException.cs` |

