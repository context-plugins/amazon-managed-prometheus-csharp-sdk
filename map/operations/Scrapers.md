<!-- Generated file — do not edit; regenerated with the SDK. -->

# Scrapers — operations

Accessor: `client.Scrapers` · Source: `src/AmazonManagedPrometheus/Api/Scrapers.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateScraper

- **Auth**: `options.Sigv4`
- **Signature**: `CreateScraper(CreateScraperRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateScraperResponse`
- **Error**: `ApiException<CreateScraperError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateScraperRequest` | `src/AmazonManagedPrometheus/Requests/Scrapers/CreateScraperRequest.cs` |
| `ScrapersRequest` | `src/AmazonManagedPrometheus/Models/ScrapersRequest.cs` |
| `CreateScraperResponse` | `src/AmazonManagedPrometheus/Models/CreateScraperResponse.cs` |
| `CreateScraperError` | `src/AmazonManagedPrometheus/Errors/CreateScraperError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedPrometheus/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DeleteScraper

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteScraper(DeleteScraperRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScraperId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `DeleteScraperResponse`
- **Error**: `ApiException<DeleteScraperError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteScraperRequest` | `src/AmazonManagedPrometheus/Requests/Scrapers/DeleteScraperRequest.cs` |
| `DeleteScraperResponse` | `src/AmazonManagedPrometheus/Models/DeleteScraperResponse.cs` |
| `DeleteScraperError` | `src/AmazonManagedPrometheus/Errors/DeleteScraperError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### DescribeScraper

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeScraper(DescribeScraperRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScraperId`
- **Returns**: `DescribeScraperResponse`
- **Error**: `ApiException<DescribeScraperError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeScraperRequest` | `src/AmazonManagedPrometheus/Requests/Scrapers/DescribeScraperRequest.cs` |
| `DescribeScraperResponse` | `src/AmazonManagedPrometheus/Models/DescribeScraperResponse.cs` |
| `DescribeScraperError` | `src/AmazonManagedPrometheus/Errors/DescribeScraperError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### ListScrapers

- **Auth**: `options.Sigv4`
- **Signature**: `ListScrapers(ListScrapersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListScrapersResponse`
- **Error**: `ApiException<ListScrapersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListScrapersRequest` | `src/AmazonManagedPrometheus/Requests/Scrapers/ListScrapersRequest.cs` |
| `ListScrapersResponse` | `src/AmazonManagedPrometheus/Models/ListScrapersResponse.cs` |
| `ListScrapersError` | `src/AmazonManagedPrometheus/Errors/ListScrapersError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

### UpdateScraper

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateScraper(UpdateScraperRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScraperId`
- **Returns**: `UpdateScraperResponse`
- **Error**: `ApiException<UpdateScraperError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateScraperRequest` | `src/AmazonManagedPrometheus/Requests/Scrapers/UpdateScraperRequest.cs` |
| `ScrapersRequestUpdateScraper` | `src/AmazonManagedPrometheus/Models/ScrapersRequestUpdateScraper.cs` |
| `UpdateScraperResponse` | `src/AmazonManagedPrometheus/Models/UpdateScraperResponse.cs` |
| `UpdateScraperError` | `src/AmazonManagedPrometheus/Errors/UpdateScraperError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedPrometheus/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedPrometheus/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonManagedPrometheus/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedPrometheus/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonManagedPrometheus/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonManagedPrometheus/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedPrometheus/Models/InternalServerException.cs` |

