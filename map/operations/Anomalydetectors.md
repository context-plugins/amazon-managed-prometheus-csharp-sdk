<!-- Generated file — do not edit; regenerated with the SDK. -->

# Anomalydetectors — operations

Accessor: `client.Anomalydetectors` · Source: `src/AmazonManagedPrometheus/Api/Anomalydetectors.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAnomalyDetector

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAnomalyDetector(CreateAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `CreateAnomalyDetectorResponse`
- **Error**: `ApiException<CreateAnomalyDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAnomalyDetectorRequest` | `src/AmazonManagedPrometheus/Requests/Anomalydetectors/CreateAnomalyDetectorRequest.cs` |
| `WorkspacesAnomalydetectorsRequest` | `src/AmazonManagedPrometheus/Models/WorkspacesAnomalydetectorsRequest.cs` |
| `CreateAnomalyDetectorResponse` | `src/AmazonManagedPrometheus/Models/CreateAnomalyDetectorResponse.cs` |
| `CreateAnomalyDetectorError` | `src/AmazonManagedPrometheus/Errors/CreateAnomalyDetectorError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedPrometheus/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DeleteAnomalyDetector

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAnomalyDetector(DeleteAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `AnomalyDetectorId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Error**: `ApiException<DeleteAnomalyDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnomalyDetectorRequest` | `src/AmazonManagedPrometheus/Requests/Anomalydetectors/DeleteAnomalyDetectorRequest.cs` |
| `DeleteAnomalyDetectorError` | `src/AmazonManagedPrometheus/Errors/DeleteAnomalyDetectorError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DescribeAnomalyDetector

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAnomalyDetector(DescribeAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `AnomalyDetectorId`
- **Returns**: `DescribeAnomalyDetectorResponse`
- **Error**: `ApiException<DescribeAnomalyDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAnomalyDetectorRequest` | `src/AmazonManagedPrometheus/Requests/Anomalydetectors/DescribeAnomalyDetectorRequest.cs` |
| `DescribeAnomalyDetectorResponse` | `src/AmazonManagedPrometheus/Models/DescribeAnomalyDetectorResponse.cs` |
| `DescribeAnomalyDetectorError` | `src/AmazonManagedPrometheus/Errors/DescribeAnomalyDetectorError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### ListAnomalyDetectors

- **Auth**: `options.Sigv4`
- **Signature**: `ListAnomalyDetectors(ListAnomalyDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Query params (wire ← C#)**: `alias` ← `Alias`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAnomalyDetectorsResponse`
- **Error**: `ApiException<ListAnomalyDetectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAnomalyDetectorsRequest` | `src/AmazonManagedPrometheus/Requests/Anomalydetectors/ListAnomalyDetectorsRequest.cs` |
| `ListAnomalyDetectorsResponse` | `src/AmazonManagedPrometheus/Models/ListAnomalyDetectorsResponse.cs` |
| `ListAnomalyDetectorsError` | `src/AmazonManagedPrometheus/Errors/ListAnomalyDetectorsError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### PutAnomalyDetector

- **Auth**: `options.Sigv4`
- **Signature**: `PutAnomalyDetector(PutAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `AnomalyDetectorId`
- **Returns**: `PutAnomalyDetectorResponse`
- **Error**: `ApiException<PutAnomalyDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAnomalyDetectorRequest` | `src/AmazonManagedPrometheus/Requests/Anomalydetectors/PutAnomalyDetectorRequest.cs` |
| `WorkspacesAnomalydetectorsRequestPutAnomalyDetector` | `src/AmazonManagedPrometheus/Models/WorkspacesAnomalydetectorsRequestPutAnomalyDetector.cs` |
| `PutAnomalyDetectorResponse` | `src/AmazonManagedPrometheus/Models/PutAnomalyDetectorResponse.cs` |
| `PutAnomalyDetectorError` | `src/AmazonManagedPrometheus/Errors/PutAnomalyDetectorError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedPrometheus/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

