<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonManagedPrometheus/Api/Operations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeWorkspaceConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeWorkspaceConfiguration(DescribeWorkspaceConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `DescribeWorkspaceConfigurationResponse`
- **Error**: `ApiException<DescribeWorkspaceConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeWorkspaceConfigurationRequest` | `src/AmazonManagedPrometheus/Requests/Operations/DescribeWorkspaceConfigurationRequest.cs` |
| `DescribeWorkspaceConfigurationResponse` | `src/AmazonManagedPrometheus/Models/DescribeWorkspaceConfigurationResponse.cs` |
| `DescribeWorkspaceConfigurationError` | `src/AmazonManagedPrometheus/Errors/DescribeWorkspaceConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### GetDefaultScraperConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetDefaultScraperConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetDefaultScraperConfigurationResponse`
- **Error**: `ApiException<GetDefaultScraperConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDefaultScraperConfigurationResponse` | `src/AmazonManagedPrometheus/Models/GetDefaultScraperConfigurationResponse.cs` |
| `GetDefaultScraperConfigurationError` | `src/AmazonManagedPrometheus/Errors/GetDefaultScraperConfigurationError.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### UpdateWorkspaceConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWorkspaceConfiguration(UpdateWorkspaceConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `UpdateWorkspaceConfigurationResponse`
- **Error**: `ApiException<UpdateWorkspaceConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWorkspaceConfigurationRequest` | `src/AmazonManagedPrometheus/Requests/Operations/UpdateWorkspaceConfigurationRequest.cs` |
| `WorkspacesConfigurationRequest` | `src/AmazonManagedPrometheus/Models/WorkspacesConfigurationRequest.cs` |
| `UpdateWorkspaceConfigurationResponse` | `src/AmazonManagedPrometheus/Models/UpdateWorkspaceConfigurationResponse.cs` |
| `UpdateWorkspaceConfigurationError` | `src/AmazonManagedPrometheus/Errors/UpdateWorkspaceConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedPrometheus/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

