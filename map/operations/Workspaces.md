<!-- Generated file — do not edit; regenerated with the SDK. -->

# Workspaces — operations

Accessor: `client.Workspaces` · Source: `src/AmazonManagedPrometheus/Api/Workspaces.cs` · 18 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAlertManagerDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAlertManagerDefinition(CreateAlertManagerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `CreateAlertManagerDefinitionResponse`
- **Error**: `ApiException<CreateAlertManagerDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAlertManagerDefinitionRequest` | `src/AmazonManagedPrometheus/Requests/Workspaces/CreateAlertManagerDefinitionRequest.cs` |
| `WorkspacesAlertmanagerDefinitionRequest` | `src/AmazonManagedPrometheus/Models/WorkspacesAlertmanagerDefinitionRequest.cs` |
| `CreateAlertManagerDefinitionResponse` | `src/AmazonManagedPrometheus/Models/CreateAlertManagerDefinitionResponse.cs` |
| `CreateAlertManagerDefinitionError` | `src/AmazonManagedPrometheus/Errors/CreateAlertManagerDefinitionError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedPrometheus/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### CreateLoggingConfiguration2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLoggingConfiguration2(CreateLoggingConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `CreateLoggingConfigurationResponse`
- **Error**: `ApiException<CreateLoggingConfiguration2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLoggingConfiguration2Request` | `src/AmazonManagedPrometheus/Requests/Workspaces/CreateLoggingConfiguration2Request.cs` |
| `WorkspacesLoggingRequest` | `src/AmazonManagedPrometheus/Models/WorkspacesLoggingRequest.cs` |
| `CreateLoggingConfigurationResponse` | `src/AmazonManagedPrometheus/Models/CreateLoggingConfigurationResponse.cs` |
| `CreateLoggingConfiguration2Error` | `src/AmazonManagedPrometheus/Errors/CreateLoggingConfiguration2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### CreateRuleGroupsNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRuleGroupsNamespace(CreateRuleGroupsNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `CreateRuleGroupsNamespaceResponse`
- **Error**: `ApiException<CreateRuleGroupsNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRuleGroupsNamespaceRequest` | `src/AmazonManagedPrometheus/Requests/Workspaces/CreateRuleGroupsNamespaceRequest.cs` |
| `WorkspacesRulegroupsnamespacesRequest` | `src/AmazonManagedPrometheus/Models/WorkspacesRulegroupsnamespacesRequest.cs` |
| `CreateRuleGroupsNamespaceResponse` | `src/AmazonManagedPrometheus/Models/CreateRuleGroupsNamespaceResponse.cs` |
| `CreateRuleGroupsNamespaceError` | `src/AmazonManagedPrometheus/Errors/CreateRuleGroupsNamespaceError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedPrometheus/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### CreateWorkspace

- **Auth**: `options.Sigv4`
- **Signature**: `CreateWorkspace(CreateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateWorkspaceResponse`
- **Error**: `ApiException<CreateWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWorkspaceRequest` | `src/AmazonManagedPrometheus/Requests/Workspaces/CreateWorkspaceRequest.cs` |
| `WorkspacesRequest` | `src/AmazonManagedPrometheus/Models/WorkspacesRequest.cs` |
| `CreateWorkspaceResponse` | `src/AmazonManagedPrometheus/Models/CreateWorkspaceResponse.cs` |
| `CreateWorkspaceError` | `src/AmazonManagedPrometheus/Errors/CreateWorkspaceError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedPrometheus/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DeleteAlertManagerDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAlertManagerDefinition(DeleteAlertManagerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Error**: `ApiException<DeleteAlertManagerDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAlertManagerDefinitionRequest` | `src/AmazonManagedPrometheus/Requests/Workspaces/DeleteAlertManagerDefinitionRequest.cs` |
| `DeleteAlertManagerDefinitionError` | `src/AmazonManagedPrometheus/Errors/DeleteAlertManagerDefinitionError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DeleteLoggingConfiguration2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLoggingConfiguration2(DeleteLoggingConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Error**: `ApiException<DeleteLoggingConfiguration2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLoggingConfiguration2Request` | `src/AmazonManagedPrometheus/Requests/Workspaces/DeleteLoggingConfiguration2Request.cs` |
| `DeleteLoggingConfiguration2Error` | `src/AmazonManagedPrometheus/Errors/DeleteLoggingConfiguration2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DeleteRuleGroupsNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRuleGroupsNamespace(DeleteRuleGroupsNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `Name`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Error**: `ApiException<DeleteRuleGroupsNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRuleGroupsNamespaceRequest` | `src/AmazonManagedPrometheus/Requests/Workspaces/DeleteRuleGroupsNamespaceRequest.cs` |
| `DeleteRuleGroupsNamespaceError` | `src/AmazonManagedPrometheus/Errors/DeleteRuleGroupsNamespaceError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DeleteWorkspace

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWorkspace(DeleteWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Error**: `ApiException<DeleteWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWorkspaceRequest` | `src/AmazonManagedPrometheus/Requests/Workspaces/DeleteWorkspaceRequest.cs` |
| `DeleteWorkspaceError` | `src/AmazonManagedPrometheus/Errors/DeleteWorkspaceError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DescribeAlertManagerDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAlertManagerDefinition(DescribeAlertManagerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `DescribeAlertManagerDefinitionResponse`
- **Error**: `ApiException<DescribeAlertManagerDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAlertManagerDefinitionRequest` | `src/AmazonManagedPrometheus/Requests/Workspaces/DescribeAlertManagerDefinitionRequest.cs` |
| `DescribeAlertManagerDefinitionResponse` | `src/AmazonManagedPrometheus/Models/DescribeAlertManagerDefinitionResponse.cs` |
| `DescribeAlertManagerDefinitionError` | `src/AmazonManagedPrometheus/Errors/DescribeAlertManagerDefinitionError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DescribeLoggingConfiguration2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLoggingConfiguration2(DescribeLoggingConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `DescribeLoggingConfigurationResponse`
- **Error**: `ApiException<DescribeLoggingConfiguration2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLoggingConfiguration2Request` | `src/AmazonManagedPrometheus/Requests/Workspaces/DescribeLoggingConfiguration2Request.cs` |
| `DescribeLoggingConfigurationResponse` | `src/AmazonManagedPrometheus/Models/DescribeLoggingConfigurationResponse.cs` |
| `DescribeLoggingConfiguration2Error` | `src/AmazonManagedPrometheus/Errors/DescribeLoggingConfiguration2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DescribeRuleGroupsNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRuleGroupsNamespace(DescribeRuleGroupsNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `Name`
- **Returns**: `DescribeRuleGroupsNamespaceResponse`
- **Error**: `ApiException<DescribeRuleGroupsNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRuleGroupsNamespaceRequest` | `src/AmazonManagedPrometheus/Requests/Workspaces/DescribeRuleGroupsNamespaceRequest.cs` |
| `DescribeRuleGroupsNamespaceResponse` | `src/AmazonManagedPrometheus/Models/DescribeRuleGroupsNamespaceResponse.cs` |
| `DescribeRuleGroupsNamespaceError` | `src/AmazonManagedPrometheus/Errors/DescribeRuleGroupsNamespaceError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DescribeWorkspace

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeWorkspace(DescribeWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `DescribeWorkspaceResponse`
- **Error**: `ApiException<DescribeWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeWorkspaceRequest` | `src/AmazonManagedPrometheus/Requests/Workspaces/DescribeWorkspaceRequest.cs` |
| `DescribeWorkspaceResponse` | `src/AmazonManagedPrometheus/Models/DescribeWorkspaceResponse.cs` |
| `DescribeWorkspaceError` | `src/AmazonManagedPrometheus/Errors/DescribeWorkspaceError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### ListRuleGroupsNamespaces

- **Auth**: `options.Sigv4`
- **Signature**: `ListRuleGroupsNamespaces(ListRuleGroupsNamespacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Query params (wire ← C#)**: `name` ← `Name`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListRuleGroupsNamespacesResponse`
- **Error**: `ApiException<ListRuleGroupsNamespacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRuleGroupsNamespacesRequest` | `src/AmazonManagedPrometheus/Requests/Workspaces/ListRuleGroupsNamespacesRequest.cs` |
| `ListRuleGroupsNamespacesResponse` | `src/AmazonManagedPrometheus/Models/ListRuleGroupsNamespacesResponse.cs` |
| `ListRuleGroupsNamespacesError` | `src/AmazonManagedPrometheus/Errors/ListRuleGroupsNamespacesError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### ListWorkspaces

- **Auth**: `options.Sigv4`
- **Signature**: `ListWorkspaces(ListWorkspacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `alias` ← `Alias`, `maxResults` ← `MaxResults`
- **Returns**: `ListWorkspacesResponse`
- **Error**: `ApiException<ListWorkspacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWorkspacesRequest` | `src/AmazonManagedPrometheus/Requests/Workspaces/ListWorkspacesRequest.cs` |
| `ListWorkspacesResponse` | `src/AmazonManagedPrometheus/Models/ListWorkspacesResponse.cs` |
| `ListWorkspacesError` | `src/AmazonManagedPrometheus/Errors/ListWorkspacesError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### PutAlertManagerDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `PutAlertManagerDefinition(PutAlertManagerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `PutAlertManagerDefinitionResponse`
- **Error**: `ApiException<PutAlertManagerDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAlertManagerDefinitionRequest` | `src/AmazonManagedPrometheus/Requests/Workspaces/PutAlertManagerDefinitionRequest.cs` |
| `WorkspacesAlertmanagerDefinitionRequestPutAlertManagerDefinition` | `src/AmazonManagedPrometheus/Models/WorkspacesAlertmanagerDefinitionRequestPutAlertManagerDefinition.cs` |
| `PutAlertManagerDefinitionResponse` | `src/AmazonManagedPrometheus/Models/PutAlertManagerDefinitionResponse.cs` |
| `PutAlertManagerDefinitionError` | `src/AmazonManagedPrometheus/Errors/PutAlertManagerDefinitionError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedPrometheus/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### PutRuleGroupsNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `PutRuleGroupsNamespace(PutRuleGroupsNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `Name`
- **Returns**: `PutRuleGroupsNamespaceResponse`
- **Error**: `ApiException<PutRuleGroupsNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutRuleGroupsNamespaceRequest` | `src/AmazonManagedPrometheus/Requests/Workspaces/PutRuleGroupsNamespaceRequest.cs` |
| `WorkspacesRulegroupsnamespacesRequestPutRuleGroupsNamespace` | `src/AmazonManagedPrometheus/Models/WorkspacesRulegroupsnamespacesRequestPutRuleGroupsNamespace.cs` |
| `PutRuleGroupsNamespaceResponse` | `src/AmazonManagedPrometheus/Models/PutRuleGroupsNamespaceResponse.cs` |
| `PutRuleGroupsNamespaceError` | `src/AmazonManagedPrometheus/Errors/PutRuleGroupsNamespaceError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedPrometheus/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### UpdateLoggingConfiguration2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLoggingConfiguration2(UpdateLoggingConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `UpdateLoggingConfigurationResponse`
- **Error**: `ApiException<UpdateLoggingConfiguration2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLoggingConfiguration2Request` | `src/AmazonManagedPrometheus/Requests/Workspaces/UpdateLoggingConfiguration2Request.cs` |
| `WorkspacesLoggingRequestUpdateLoggingConfiguration` | `src/AmazonManagedPrometheus/Models/WorkspacesLoggingRequestUpdateLoggingConfiguration.cs` |
| `UpdateLoggingConfigurationResponse` | `src/AmazonManagedPrometheus/Models/UpdateLoggingConfigurationResponse.cs` |
| `UpdateLoggingConfiguration2Error` | `src/AmazonManagedPrometheus/Errors/UpdateLoggingConfiguration2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### UpdateWorkspaceAlias

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWorkspaceAlias(UpdateWorkspaceAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `string`
- **Error**: `ApiException<UpdateWorkspaceAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWorkspaceAliasRequest` | `src/AmazonManagedPrometheus/Requests/Workspaces/UpdateWorkspaceAliasRequest.cs` |
| `WorkspacesAliasRequest` | `src/AmazonManagedPrometheus/Models/WorkspacesAliasRequest.cs` |
| `UpdateWorkspaceAliasError` | `src/AmazonManagedPrometheus/Errors/UpdateWorkspaceAliasError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedPrometheus/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

