<!-- Generated file — do not edit; regenerated with the SDK. -->

# LoggingConfiguration — operations

Accessor: `client.LoggingConfiguration` · Source: `src/AmazonManagedPrometheus/Api/LoggingConfiguration.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteScraperLoggingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteScraperLoggingConfiguration(DeleteScraperLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScraperId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Error**: `ApiException<DeleteScraperLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteScraperLoggingConfigurationRequest` | `src/AmazonManagedPrometheus/Requests/LoggingConfiguration/DeleteScraperLoggingConfigurationRequest.cs` |
| `DeleteScraperLoggingConfigurationError` | `src/AmazonManagedPrometheus/Errors/DeleteScraperLoggingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DescribeScraperLoggingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeScraperLoggingConfiguration(DescribeScraperLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScraperId`
- **Returns**: `DescribeScraperLoggingConfigurationResponse`
- **Error**: `ApiException<DescribeScraperLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeScraperLoggingConfigurationRequest` | `src/AmazonManagedPrometheus/Requests/LoggingConfiguration/DescribeScraperLoggingConfigurationRequest.cs` |
| `DescribeScraperLoggingConfigurationResponse` | `src/AmazonManagedPrometheus/Models/DescribeScraperLoggingConfigurationResponse.cs` |
| `DescribeScraperLoggingConfigurationError` | `src/AmazonManagedPrometheus/Errors/DescribeScraperLoggingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### UpdateScraperLoggingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateScraperLoggingConfiguration(UpdateScraperLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScraperId`
- **Returns**: `UpdateScraperLoggingConfigurationResponse`
- **Error**: `ApiException<UpdateScraperLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateScraperLoggingConfigurationRequest` | `src/AmazonManagedPrometheus/Requests/LoggingConfiguration/UpdateScraperLoggingConfigurationRequest.cs` |
| `ScrapersLoggingConfigurationRequest` | `src/AmazonManagedPrometheus/Models/ScrapersLoggingConfigurationRequest.cs` |
| `UpdateScraperLoggingConfigurationResponse` | `src/AmazonManagedPrometheus/Models/UpdateScraperLoggingConfigurationResponse.cs` |
| `UpdateScraperLoggingConfigurationError` | `src/AmazonManagedPrometheus/Errors/UpdateScraperLoggingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

