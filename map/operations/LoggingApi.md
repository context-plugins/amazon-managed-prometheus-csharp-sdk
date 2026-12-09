<!-- Generated file — do not edit; regenerated with the SDK. -->

# LoggingApi — operations

Accessor: `client.LoggingApi` · Source: `src/AmazonManagedPrometheus/Api/LoggingApi.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLoggingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLoggingConfiguration(CreateLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `CreateLoggingConfigurationResponse`
- **Error**: `ApiException<CreateLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLoggingConfigurationRequest` | `src/AmazonManagedPrometheus/Requests/LoggingApi/CreateLoggingConfigurationRequest.cs` |
| `WorkspacesLoggingRequest` | `src/AmazonManagedPrometheus/Models/WorkspacesLoggingRequest.cs` |
| `CreateLoggingConfigurationResponse` | `src/AmazonManagedPrometheus/Models/CreateLoggingConfigurationResponse.cs` |
| `CreateLoggingConfigurationError` | `src/AmazonManagedPrometheus/Errors/CreateLoggingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### CreateQueryLoggingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateQueryLoggingConfiguration(CreateQueryLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `CreateQueryLoggingConfigurationResponse`
- **Error**: `ApiException<CreateQueryLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateQueryLoggingConfigurationRequest` | `src/AmazonManagedPrometheus/Requests/LoggingApi/CreateQueryLoggingConfigurationRequest.cs` |
| `WorkspacesLoggingQueryRequest` | `src/AmazonManagedPrometheus/Models/WorkspacesLoggingQueryRequest.cs` |
| `CreateQueryLoggingConfigurationResponse` | `src/AmazonManagedPrometheus/Models/CreateQueryLoggingConfigurationResponse.cs` |
| `CreateQueryLoggingConfigurationError` | `src/AmazonManagedPrometheus/Errors/CreateQueryLoggingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DeleteLoggingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLoggingConfiguration(DeleteLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Error**: `ApiException<DeleteLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLoggingConfigurationRequest` | `src/AmazonManagedPrometheus/Requests/LoggingApi/DeleteLoggingConfigurationRequest.cs` |
| `DeleteLoggingConfigurationError` | `src/AmazonManagedPrometheus/Errors/DeleteLoggingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DeleteQueryLoggingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteQueryLoggingConfiguration(DeleteQueryLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Error**: `ApiException<DeleteQueryLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteQueryLoggingConfigurationRequest` | `src/AmazonManagedPrometheus/Requests/LoggingApi/DeleteQueryLoggingConfigurationRequest.cs` |
| `DeleteQueryLoggingConfigurationError` | `src/AmazonManagedPrometheus/Errors/DeleteQueryLoggingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DescribeLoggingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLoggingConfiguration(DescribeLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `DescribeLoggingConfigurationResponse`
- **Error**: `ApiException<DescribeLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLoggingConfigurationRequest` | `src/AmazonManagedPrometheus/Requests/LoggingApi/DescribeLoggingConfigurationRequest.cs` |
| `DescribeLoggingConfigurationResponse` | `src/AmazonManagedPrometheus/Models/DescribeLoggingConfigurationResponse.cs` |
| `DescribeLoggingConfigurationError` | `src/AmazonManagedPrometheus/Errors/DescribeLoggingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DescribeQueryLoggingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeQueryLoggingConfiguration(DescribeQueryLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `DescribeQueryLoggingConfigurationResponse`
- **Error**: `ApiException<DescribeQueryLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeQueryLoggingConfigurationRequest` | `src/AmazonManagedPrometheus/Requests/LoggingApi/DescribeQueryLoggingConfigurationRequest.cs` |
| `DescribeQueryLoggingConfigurationResponse` | `src/AmazonManagedPrometheus/Models/DescribeQueryLoggingConfigurationResponse.cs` |
| `DescribeQueryLoggingConfigurationError` | `src/AmazonManagedPrometheus/Errors/DescribeQueryLoggingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### UpdateLoggingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLoggingConfiguration(UpdateLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `UpdateLoggingConfigurationResponse`
- **Error**: `ApiException<UpdateLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLoggingConfigurationRequest` | `src/AmazonManagedPrometheus/Requests/LoggingApi/UpdateLoggingConfigurationRequest.cs` |
| `WorkspacesLoggingRequestUpdateLoggingConfiguration` | `src/AmazonManagedPrometheus/Models/WorkspacesLoggingRequestUpdateLoggingConfiguration.cs` |
| `UpdateLoggingConfigurationResponse` | `src/AmazonManagedPrometheus/Models/UpdateLoggingConfigurationResponse.cs` |
| `UpdateLoggingConfigurationError` | `src/AmazonManagedPrometheus/Errors/UpdateLoggingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### UpdateQueryLoggingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateQueryLoggingConfiguration(UpdateQueryLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `UpdateQueryLoggingConfigurationResponse`
- **Error**: `ApiException<UpdateQueryLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateQueryLoggingConfigurationRequest` | `src/AmazonManagedPrometheus/Requests/LoggingApi/UpdateQueryLoggingConfigurationRequest.cs` |
| `WorkspacesLoggingQueryRequest` | `src/AmazonManagedPrometheus/Models/WorkspacesLoggingQueryRequest.cs` |
| `UpdateQueryLoggingConfigurationResponse` | `src/AmazonManagedPrometheus/Models/UpdateQueryLoggingConfigurationResponse.cs` |
| `UpdateQueryLoggingConfigurationError` | `src/AmazonManagedPrometheus/Errors/UpdateQueryLoggingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

