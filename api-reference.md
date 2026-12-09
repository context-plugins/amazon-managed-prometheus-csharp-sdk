# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonManagedPrometheusClient](src/AmazonManagedPrometheus/AmazonManagedPrometheusClient.cs)

## Anomalydetectors

> Source: [Anomalydetectors](src/AmazonManagedPrometheus/Api/Anomalydetectors.cs)

<details>
<summary><code>Task&lt;CreateAnomalyDetectorResponse&gt; CreateAnomalyDetector(CreateAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an anomaly detector within a workspace using the Random Cut Forest algorithm for time-series analysis. The anomaly detector analyzes Amazon Managed Service for Prometheus metrics to identify unusual patterns and behaviors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Anomalydetectors.CreateAnomalyDetector(new CreateAnomalyDetectorRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type CreateAnomalyDetectorResponse
}
catch (ApiException<CreateAnomalyDetectorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAnomalyDetectorRequest](src/AmazonManagedPrometheus/Requests/Anomalydetectors/CreateAnomalyDetectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAnomalyDetectorResponse](src/AmazonManagedPrometheus/Models/CreateAnomalyDetectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[CreateAnomalyDetectorError](src/AmazonManagedPrometheus/Errors/CreateAnomalyDetectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteAnomalyDetector(DeleteAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an anomaly detector from a workspace. This operation is idempotent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Anomalydetectors.DeleteAnomalyDetector(new DeleteAnomalyDetectorRequest
    {
        WorkspaceId = "some example string",
        AnomalyDetectorId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteAnomalyDetectorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnomalyDetectorRequest](src/AmazonManagedPrometheus/Requests/Anomalydetectors/DeleteAnomalyDetectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DeleteAnomalyDetectorError](src/AmazonManagedPrometheus/Errors/DeleteAnomalyDetectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAnomalyDetectorResponse&gt; DescribeAnomalyDetector(DescribeAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a specific anomaly detector, including its status and configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Anomalydetectors.DescribeAnomalyDetector(new DescribeAnomalyDetectorRequest
    {
        WorkspaceId = "some example string",
        AnomalyDetectorId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAnomalyDetectorResponse
}
catch (ApiException<DescribeAnomalyDetectorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAnomalyDetectorRequest](src/AmazonManagedPrometheus/Requests/Anomalydetectors/DescribeAnomalyDetectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAnomalyDetectorResponse](src/AmazonManagedPrometheus/Models/DescribeAnomalyDetectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DescribeAnomalyDetectorError](src/AmazonManagedPrometheus/Errors/DescribeAnomalyDetectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAnomalyDetectorsResponse&gt; ListAnomalyDetectors(ListAnomalyDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of anomaly detectors for a workspace with optional filtering by alias.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Anomalydetectors.ListAnomalyDetectors(new ListAnomalyDetectorsRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type ListAnomalyDetectorsResponse
}
catch (ApiException<ListAnomalyDetectorsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAnomalyDetectorsRequest](src/AmazonManagedPrometheus/Requests/Anomalydetectors/ListAnomalyDetectorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAnomalyDetectorsResponse](src/AmazonManagedPrometheus/Models/ListAnomalyDetectorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[ListAnomalyDetectorsError](src/AmazonManagedPrometheus/Errors/ListAnomalyDetectorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutAnomalyDetectorResponse&gt; PutAnomalyDetector(PutAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

When you call PutAnomalyDetector, the operation creates a new anomaly detector if one doesn't exist, or updates an existing one. Each call to this operation triggers a complete retraining of the detector, which includes querying the minimum required samples and backfilling the detector with historical data. This process occurs regardless of whether you're making a minor change like updating the evaluation interval or making more substantial modifications. The operation serves as the single method for creating, updating, and retraining anomaly detectors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Anomalydetectors.PutAnomalyDetector(new PutAnomalyDetectorRequest
    {
        WorkspaceId = "some example string",
        AnomalyDetectorId = "some example string",
    });
    // TODO: Handle 'response' of type PutAnomalyDetectorResponse
}
catch (ApiException<PutAnomalyDetectorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAnomalyDetectorRequest](src/AmazonManagedPrometheus/Requests/Anomalydetectors/PutAnomalyDetectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutAnomalyDetectorResponse](src/AmazonManagedPrometheus/Models/PutAnomalyDetectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[PutAnomalyDetectorError](src/AmazonManagedPrometheus/Errors/PutAnomalyDetectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LoggingApi

> Source: [LoggingApi](src/AmazonManagedPrometheus/Api/LoggingApi.cs)

<details>
<summary><code>Task&lt;CreateLoggingConfigurationResponse&gt; CreateLoggingConfiguration(CreateLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The CreateLoggingConfiguration operation creates rules and alerting logging configuration for the workspace. Use this operation to set the CloudWatch log group to which the logs will be published to. These logging configurations are only for rules and alerting logs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingApi.CreateLoggingConfiguration(new CreateLoggingConfigurationRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type CreateLoggingConfigurationResponse
}
catch (ApiException<CreateLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLoggingConfigurationRequest](src/AmazonManagedPrometheus/Requests/LoggingApi/CreateLoggingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateLoggingConfigurationResponse](src/AmazonManagedPrometheus/Models/CreateLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[CreateLoggingConfigurationError](src/AmazonManagedPrometheus/Errors/CreateLoggingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateQueryLoggingConfigurationResponse&gt; CreateQueryLoggingConfiguration(CreateQueryLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a query logging configuration for the specified workspace. This operation enables logging of queries that exceed the specified QSP threshold.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingApi.CreateQueryLoggingConfiguration(new CreateQueryLoggingConfigurationRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type CreateQueryLoggingConfigurationResponse
}
catch (ApiException<CreateQueryLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateQueryLoggingConfigurationRequest](src/AmazonManagedPrometheus/Requests/LoggingApi/CreateQueryLoggingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateQueryLoggingConfigurationResponse](src/AmazonManagedPrometheus/Models/CreateQueryLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[CreateQueryLoggingConfigurationError](src/AmazonManagedPrometheus/Errors/CreateQueryLoggingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteLoggingConfiguration(DeleteLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the rules and alerting logging configuration for a workspace. These logging configurations are only for rules and alerting logs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingApi.DeleteLoggingConfiguration(new DeleteLoggingConfigurationRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLoggingConfigurationRequest](src/AmazonManagedPrometheus/Requests/LoggingApi/DeleteLoggingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DeleteLoggingConfigurationError](src/AmazonManagedPrometheus/Errors/DeleteLoggingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteQueryLoggingConfiguration(DeleteQueryLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the query logging configuration for the specified workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingApi.DeleteQueryLoggingConfiguration(new DeleteQueryLoggingConfigurationRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteQueryLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteQueryLoggingConfigurationRequest](src/AmazonManagedPrometheus/Requests/LoggingApi/DeleteQueryLoggingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DeleteQueryLoggingConfigurationError](src/AmazonManagedPrometheus/Errors/DeleteQueryLoggingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeLoggingConfigurationResponse&gt; DescribeLoggingConfiguration(DescribeLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns complete information about the current rules and alerting logging configuration of the workspace. These logging configurations are only for rules and alerting logs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingApi.DescribeLoggingConfiguration(new DescribeLoggingConfigurationRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeLoggingConfigurationResponse
}
catch (ApiException<DescribeLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLoggingConfigurationRequest](src/AmazonManagedPrometheus/Requests/LoggingApi/DescribeLoggingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeLoggingConfigurationResponse](src/AmazonManagedPrometheus/Models/DescribeLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DescribeLoggingConfigurationError](src/AmazonManagedPrometheus/Errors/DescribeLoggingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeQueryLoggingConfigurationResponse&gt; DescribeQueryLoggingConfiguration(DescribeQueryLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the details of the query logging configuration for the specified workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingApi.DescribeQueryLoggingConfiguration(
        new DescribeQueryLoggingConfigurationRequest { WorkspaceId = "some example string" });
    // TODO: Handle 'response' of type DescribeQueryLoggingConfigurationResponse
}
catch (ApiException<DescribeQueryLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeQueryLoggingConfigurationRequest](src/AmazonManagedPrometheus/Requests/LoggingApi/DescribeQueryLoggingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeQueryLoggingConfigurationResponse](src/AmazonManagedPrometheus/Models/DescribeQueryLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DescribeQueryLoggingConfigurationError](src/AmazonManagedPrometheus/Errors/DescribeQueryLoggingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateLoggingConfigurationResponse&gt; UpdateLoggingConfiguration(UpdateLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the log group ARN or the workspace ID of the current rules and alerting logging configuration. These logging configurations are only for rules and alerting logs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingApi.UpdateLoggingConfiguration(new UpdateLoggingConfigurationRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateLoggingConfigurationResponse
}
catch (ApiException<UpdateLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLoggingConfigurationRequest](src/AmazonManagedPrometheus/Requests/LoggingApi/UpdateLoggingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateLoggingConfigurationResponse](src/AmazonManagedPrometheus/Models/UpdateLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[UpdateLoggingConfigurationError](src/AmazonManagedPrometheus/Errors/UpdateLoggingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateQueryLoggingConfigurationResponse&gt; UpdateQueryLoggingConfiguration(UpdateQueryLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the query logging configuration for the specified workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingApi.UpdateQueryLoggingConfiguration(new UpdateQueryLoggingConfigurationRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateQueryLoggingConfigurationResponse
}
catch (ApiException<UpdateQueryLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateQueryLoggingConfigurationRequest](src/AmazonManagedPrometheus/Requests/LoggingApi/UpdateQueryLoggingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateQueryLoggingConfigurationResponse](src/AmazonManagedPrometheus/Models/UpdateQueryLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[UpdateQueryLoggingConfigurationError](src/AmazonManagedPrometheus/Errors/UpdateQueryLoggingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LoggingConfiguration

> Source: [LoggingConfiguration](src/AmazonManagedPrometheus/Api/LoggingConfiguration.cs)

<details>
<summary><code>Task&lt;string&gt; DeleteScraperLoggingConfiguration(DeleteScraperLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the logging configuration for a Amazon Managed Service for Prometheus scraper.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingConfiguration.DeleteScraperLoggingConfiguration(
        new DeleteScraperLoggingConfigurationRequest { ScraperId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteScraperLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteScraperLoggingConfigurationRequest](src/AmazonManagedPrometheus/Requests/LoggingConfiguration/DeleteScraperLoggingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DeleteScraperLoggingConfigurationError](src/AmazonManagedPrometheus/Errors/DeleteScraperLoggingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeScraperLoggingConfigurationResponse&gt; DescribeScraperLoggingConfiguration(DescribeScraperLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the logging configuration for a Amazon Managed Service for Prometheus scraper.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingConfiguration.DescribeScraperLoggingConfiguration(
        new DescribeScraperLoggingConfigurationRequest { ScraperId = "some example string" });
    // TODO: Handle 'response' of type DescribeScraperLoggingConfigurationResponse
}
catch (ApiException<DescribeScraperLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeScraperLoggingConfigurationRequest](src/AmazonManagedPrometheus/Requests/LoggingConfiguration/DescribeScraperLoggingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeScraperLoggingConfigurationResponse](src/AmazonManagedPrometheus/Models/DescribeScraperLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DescribeScraperLoggingConfigurationError](src/AmazonManagedPrometheus/Errors/DescribeScraperLoggingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateScraperLoggingConfigurationResponse&gt; UpdateScraperLoggingConfiguration(UpdateScraperLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the logging configuration for a Amazon Managed Service for Prometheus scraper.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingConfiguration.UpdateScraperLoggingConfiguration(
        new UpdateScraperLoggingConfigurationRequest { ScraperId = "some example string" });
    // TODO: Handle 'response' of type UpdateScraperLoggingConfigurationResponse
}
catch (ApiException<UpdateScraperLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateScraperLoggingConfigurationRequest](src/AmazonManagedPrometheus/Requests/LoggingConfiguration/UpdateScraperLoggingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateScraperLoggingConfigurationResponse](src/AmazonManagedPrometheus/Models/UpdateScraperLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[UpdateScraperLoggingConfigurationError](src/AmazonManagedPrometheus/Errors/UpdateScraperLoggingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonManagedPrometheus/Api/Operations.cs)

<details>
<summary><code>Task&lt;DescribeWorkspaceConfigurationResponse&gt; DescribeWorkspaceConfiguration(DescribeWorkspaceConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to return information about the configuration of a workspace. The configuration details returned include workspace configuration status, label set limits, and retention period.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeWorkspaceConfiguration(new DescribeWorkspaceConfigurationRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeWorkspaceConfigurationResponse
}
catch (ApiException<DescribeWorkspaceConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeWorkspaceConfigurationRequest](src/AmazonManagedPrometheus/Requests/Operations/DescribeWorkspaceConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeWorkspaceConfigurationResponse](src/AmazonManagedPrometheus/Models/DescribeWorkspaceConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DescribeWorkspaceConfigurationError](src/AmazonManagedPrometheus/Errors/DescribeWorkspaceConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDefaultScraperConfigurationResponse&gt; GetDefaultScraperConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The GetDefaultScraperConfiguration operation returns the default scraper configuration used when Amazon EKS creates a scraper for you.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetDefaultScraperConfiguration();
    // TODO: Handle 'response' of type GetDefaultScraperConfigurationResponse
}
catch (ApiException<GetDefaultScraperConfigurationError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDefaultScraperConfigurationResponse](src/AmazonManagedPrometheus/Models/GetDefaultScraperConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[GetDefaultScraperConfigurationError](src/AmazonManagedPrometheus/Errors/GetDefaultScraperConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateWorkspaceConfigurationResponse&gt; UpdateWorkspaceConfiguration(UpdateWorkspaceConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to create or update the label sets, label set limits, and retention period of a workspace. You must specify at least one of limitsPerLabelSet or retentionPeriodInDays for the request to be valid.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateWorkspaceConfiguration(new UpdateWorkspaceConfigurationRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateWorkspaceConfigurationResponse
}
catch (ApiException<UpdateWorkspaceConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWorkspaceConfigurationRequest](src/AmazonManagedPrometheus/Requests/Operations/UpdateWorkspaceConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateWorkspaceConfigurationResponse](src/AmazonManagedPrometheus/Models/UpdateWorkspaceConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[UpdateWorkspaceConfigurationError](src/AmazonManagedPrometheus/Errors/UpdateWorkspaceConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Policy

> Source: [Policy](src/AmazonManagedPrometheus/Api/Policy.cs)

<details>
<summary><code>Task&lt;string&gt; DeleteResourcePolicy(DeleteResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the resource-based policy attached to an Amazon Managed Service for Prometheus workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.DeleteResourcePolicy(new DeleteResourcePolicyRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteResourcePolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourcePolicyRequest](src/AmazonManagedPrometheus/Requests/Policy/DeleteResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DeleteResourcePolicyError](src/AmazonManagedPrometheus/Errors/DeleteResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeResourcePolicyResponse&gt; DescribeResourcePolicy(DescribeResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the resource-based policy attached to an Amazon Managed Service for Prometheus workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.DescribeResourcePolicy(new DescribeResourcePolicyRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeResourcePolicyResponse
}
catch (ApiException<DescribeResourcePolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeResourcePolicyRequest](src/AmazonManagedPrometheus/Requests/Policy/DescribeResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeResourcePolicyResponse](src/AmazonManagedPrometheus/Models/DescribeResourcePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DescribeResourcePolicyError](src/AmazonManagedPrometheus/Errors/DescribeResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutResourcePolicyResponse&gt; PutResourcePolicy(PutResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a resource-based policy for an Amazon Managed Service for Prometheus workspace. Use resource-based policies to grant permissions to other AWS accounts or services to access your workspace. Only Prometheus-compatible APIs can be used for workspace sharing. You can add non-Prometheus-compatible APIs to the policy, but they will be ignored. For more information, see Prometheus-compatible APIs in the Amazon Managed Service for Prometheus User Guide. If your workspace uses customer-managed KMS keys for encryption, you must grant the principals in your resource-based policy access to those KMS keys. You can do this by creating KMS grants. For more information, see CreateGrant in the AWS Key Management Service API Reference and Encryption at rest in the Amazon Managed Service for Prometheus User Guide. For more information about working with IAM, see Using Amazon Managed Service for Prometheus with IAM in the Amazon Managed Service for Prometheus User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.PutResourcePolicy(new PutResourcePolicyRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type PutResourcePolicyResponse
}
catch (ApiException<PutResourcePolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutResourcePolicyRequest](src/AmazonManagedPrometheus/Requests/Policy/PutResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutResourcePolicyResponse](src/AmazonManagedPrometheus/Models/PutResourcePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[PutResourcePolicyError](src/AmazonManagedPrometheus/Errors/PutResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Scrapers

> Source: [Scrapers](src/AmazonManagedPrometheus/Api/Scrapers.cs)

<details>
<summary><code>Task&lt;CreateScraperResponse&gt; CreateScraper(CreateScraperRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a scraper to collect metrics from Prometheus-compatible sources. The scraper sends the collected metrics to Amazon Managed Service for Prometheus workspaces or CloudWatch datasets. You can configure scrapers to collect metrics from Amazon EKS clusters, Amazon MSK clusters, or from VPC-based sources that support DNS-based service discovery. Scrapers are flexible. You can configure a scraper to control which metrics to collect, the frequency of collection, which transformations to apply to the metrics, and more. An IAM role will be created for you that Amazon Managed Service for Prometheus uses to access the metrics in your source. You must configure this role with a policy that allows it to scrape metrics from your source. For Amazon EKS sources, see Configuring your Amazon EKS cluster in the Amazon Managed Service for Prometheus User Guide. For a Kafka exporter, grant this role access with a cluster policy on the Amazon MSK cluster instead. For details, see KafkaExporterConfiguration. The scrapeConfiguration parameter contains the base-64 encoded YAML configuration for the scraper. When creating a scraper, the service creates a Network Interface in each Availability Zone th

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scrapers.CreateScraper(new CreateScraperRequest
    {
        Body = new ScrapersRequest
        {
            Alias = "alias",
            ScrapeConfiguration = new ScrapeConfiguration { ConfigurationBlob = "blob" },
            Source = new Source
            {
                EksConfiguration = new EksConfiguration
                {
                    ClusterArn = "arn:aws:eks:us-west-2:123456789012:cluster/example",
                    SecurityGroupIds = ["sg-abc123"],
                    SubnetIds = ["subnet-abc123"],
                },
            },
            Destination = new Destination
            {
                AmpConfiguration = new AmpConfiguration
                {
                    WorkspaceArn = "arn:aws:aps:us-west-2:123456789012:workspace/ws-ogh2u499-ce12-hg89-v6c7-123412341234",
                },
            },
            ClientToken = "token",
            Tags = new Dictionary<string, string> { ["exampleTag"] = "exampleValue" },
        },
    });
    // TODO: Handle 'response' of type CreateScraperResponse
}
catch (ApiException<CreateScraperError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateScraperRequest](src/AmazonManagedPrometheus/Requests/Scrapers/CreateScraperRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateScraperResponse](src/AmazonManagedPrometheus/Models/CreateScraperResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[CreateScraperError](src/AmazonManagedPrometheus/Errors/CreateScraperError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteScraperResponse&gt; DeleteScraper(DeleteScraperRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The DeleteScraper operation deletes one scraper, and stops any metrics collection that the scraper performs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scrapers.DeleteScraper(new DeleteScraperRequest { ScraperId = "some example string" });
    // TODO: Handle 'response' of type DeleteScraperResponse
}
catch (ApiException<DeleteScraperError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteScraperRequest](src/AmazonManagedPrometheus/Requests/Scrapers/DeleteScraperRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteScraperResponse](src/AmazonManagedPrometheus/Models/DeleteScraperResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DeleteScraperError](src/AmazonManagedPrometheus/Errors/DeleteScraperError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeScraperResponse&gt; DescribeScraper(DescribeScraperRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The DescribeScraper operation displays information about an existing scraper.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scrapers.DescribeScraper(new DescribeScraperRequest
    {
        ScraperId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeScraperResponse
}
catch (ApiException<DescribeScraperError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeScraperRequest](src/AmazonManagedPrometheus/Requests/Scrapers/DescribeScraperRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeScraperResponse](src/AmazonManagedPrometheus/Models/DescribeScraperResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DescribeScraperError](src/AmazonManagedPrometheus/Errors/DescribeScraperError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListScrapersResponse&gt; ListScrapers(ListScrapersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The ListScrapers operation lists all of the scrapers in your account. This includes scrapers being created or deleted. You can optionally filter the returned list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scrapers.ListScrapers(new ListScrapersRequest());
    // TODO: Handle 'response' of type ListScrapersResponse
}
catch (ApiException<ListScrapersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListScrapersRequest](src/AmazonManagedPrometheus/Requests/Scrapers/ListScrapersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListScrapersResponse](src/AmazonManagedPrometheus/Models/ListScrapersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[ListScrapersError](src/AmazonManagedPrometheus/Errors/ListScrapersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateScraperResponse&gt; UpdateScraper(UpdateScraperRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing scraper. You can't use this function to update the source from which the scraper is collecting metrics. To change the source, delete the scraper and create a new one.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scrapers.UpdateScraper(new UpdateScraperRequest
    {
        ScraperId = "some example string",
        Body = new ScrapersRequestUpdateScraper
        {
            Alias = "alias-update",
            ScrapeConfiguration = new ScrapeConfiguration { ConfigurationBlob = "blob-update" },
            Destination = new Destination
            {
                AmpConfiguration = new AmpConfiguration
                {
                    WorkspaceArn = "arn:aws:aps:us-west-2:123456789012:workspace/ws-ogh2u499-ce12-hg89-v6c7-123412341234-update",
                },
            },
            ClientToken = "token",
        },
    });
    // TODO: Handle 'response' of type UpdateScraperResponse
}
catch (ApiException<UpdateScraperError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateScraperRequest](src/AmazonManagedPrometheus/Requests/Scrapers/UpdateScraperRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateScraperResponse](src/AmazonManagedPrometheus/Models/UpdateScraperResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[UpdateScraperError](src/AmazonManagedPrometheus/Errors/UpdateScraperError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonManagedPrometheus/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The ListTagsForResource operation returns the tags that are associated with an Amazon Managed Service for Prometheus resource. Currently, the only resources that can be tagged are scrapers, workspaces, and rule groups namespaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonManagedPrometheus/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonManagedPrometheus/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonManagedPrometheus/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The TagResource operation associates tags with an Amazon Managed Service for Prometheus resource. The only resources that can be tagged are rule groups namespaces, scrapers, and workspaces. If you specify a new tag key for the resource, this tag is appended to the list of tags associated with the resource. If you specify a tag key that is already associated with the resource, the new tag value that you specify replaces the previous value for that tag. To remove a tag, use UntagResource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonManagedPrometheus/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonManagedPrometheus/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified tags from an Amazon Managed Service for Prometheus resource. The only resources that can be tagged are rule groups namespaces, scrapers, and workspaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonManagedPrometheus/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonManagedPrometheus/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Workspaces

> Source: [Workspaces](src/AmazonManagedPrometheus/Api/Workspaces.cs)

<details>
<summary><code>Task&lt;CreateAlertManagerDefinitionResponse&gt; CreateAlertManagerDefinition(CreateAlertManagerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The CreateAlertManagerDefinition operation creates the alert manager definition in a workspace. If a workspace already has an alert manager definition, don't use this operation to update it. Instead, use PutAlertManagerDefinition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.CreateAlertManagerDefinition(new CreateAlertManagerDefinitionRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type CreateAlertManagerDefinitionResponse
}
catch (ApiException<CreateAlertManagerDefinitionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAlertManagerDefinitionRequest](src/AmazonManagedPrometheus/Requests/Workspaces/CreateAlertManagerDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAlertManagerDefinitionResponse](src/AmazonManagedPrometheus/Models/CreateAlertManagerDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[CreateAlertManagerDefinitionError](src/AmazonManagedPrometheus/Errors/CreateAlertManagerDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateLoggingConfigurationResponse&gt; CreateLoggingConfiguration2(CreateLoggingConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The CreateLoggingConfiguration operation creates rules and alerting logging configuration for the workspace. Use this operation to set the CloudWatch log group to which the logs will be published to. These logging configurations are only for rules and alerting logs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.CreateLoggingConfiguration2(new CreateLoggingConfiguration2Request
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type CreateLoggingConfigurationResponse
}
catch (ApiException<CreateLoggingConfiguration2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLoggingConfiguration2Request](src/AmazonManagedPrometheus/Requests/Workspaces/CreateLoggingConfiguration2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateLoggingConfigurationResponse](src/AmazonManagedPrometheus/Models/CreateLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[CreateLoggingConfiguration2Error](src/AmazonManagedPrometheus/Errors/CreateLoggingConfiguration2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateRuleGroupsNamespaceResponse&gt; CreateRuleGroupsNamespace(CreateRuleGroupsNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The CreateRuleGroupsNamespace operation creates a rule groups namespace within a workspace. A rule groups namespace is associated with exactly one rules file. A workspace can have multiple rule groups namespaces. The combined length of a rule group namespace and a rule group name cannot exceed 721 UTF-8 bytes. Use this operation only to create new rule groups namespaces. To update an existing rule groups namespace, use PutRuleGroupsNamespace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.CreateRuleGroupsNamespace(new CreateRuleGroupsNamespaceRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type CreateRuleGroupsNamespaceResponse
}
catch (ApiException<CreateRuleGroupsNamespaceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRuleGroupsNamespaceRequest](src/AmazonManagedPrometheus/Requests/Workspaces/CreateRuleGroupsNamespaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRuleGroupsNamespaceResponse](src/AmazonManagedPrometheus/Models/CreateRuleGroupsNamespaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[CreateRuleGroupsNamespaceError](src/AmazonManagedPrometheus/Errors/CreateRuleGroupsNamespaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateWorkspaceResponse&gt; CreateWorkspace(CreateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Prometheus workspace. A workspace is a logical space dedicated to the storage and querying of Prometheus metrics. You can have one or more workspaces in each Region in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.CreateWorkspace(new CreateWorkspaceRequest());
    // TODO: Handle 'response' of type CreateWorkspaceResponse
}
catch (ApiException<CreateWorkspaceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWorkspaceRequest](src/AmazonManagedPrometheus/Requests/Workspaces/CreateWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateWorkspaceResponse](src/AmazonManagedPrometheus/Models/CreateWorkspaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[CreateWorkspaceError](src/AmazonManagedPrometheus/Errors/CreateWorkspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteAlertManagerDefinition(DeleteAlertManagerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the alert manager definition from a workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.DeleteAlertManagerDefinition(new DeleteAlertManagerDefinitionRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteAlertManagerDefinitionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAlertManagerDefinitionRequest](src/AmazonManagedPrometheus/Requests/Workspaces/DeleteAlertManagerDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DeleteAlertManagerDefinitionError](src/AmazonManagedPrometheus/Errors/DeleteAlertManagerDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteLoggingConfiguration2(DeleteLoggingConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the rules and alerting logging configuration for a workspace. These logging configurations are only for rules and alerting logs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.DeleteLoggingConfiguration2(new DeleteLoggingConfiguration2Request
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteLoggingConfiguration2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLoggingConfiguration2Request](src/AmazonManagedPrometheus/Requests/Workspaces/DeleteLoggingConfiguration2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DeleteLoggingConfiguration2Error](src/AmazonManagedPrometheus/Errors/DeleteLoggingConfiguration2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteRuleGroupsNamespace(DeleteRuleGroupsNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes one rule groups namespace and its associated rule groups definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.DeleteRuleGroupsNamespace(new DeleteRuleGroupsNamespaceRequest
    {
        WorkspaceId = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteRuleGroupsNamespaceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRuleGroupsNamespaceRequest](src/AmazonManagedPrometheus/Requests/Workspaces/DeleteRuleGroupsNamespaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DeleteRuleGroupsNamespaceError](src/AmazonManagedPrometheus/Errors/DeleteRuleGroupsNamespaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteWorkspace(DeleteWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing workspace. When you delete a workspace, the data that has been ingested into it is not immediately deleted. It will be permanently deleted within one month.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.DeleteWorkspace(new DeleteWorkspaceRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteWorkspaceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWorkspaceRequest](src/AmazonManagedPrometheus/Requests/Workspaces/DeleteWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DeleteWorkspaceError](src/AmazonManagedPrometheus/Errors/DeleteWorkspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAlertManagerDefinitionResponse&gt; DescribeAlertManagerDefinition(DescribeAlertManagerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the full information about the alert manager definition for a workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.DescribeAlertManagerDefinition(new DescribeAlertManagerDefinitionRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAlertManagerDefinitionResponse
}
catch (ApiException<DescribeAlertManagerDefinitionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAlertManagerDefinitionRequest](src/AmazonManagedPrometheus/Requests/Workspaces/DescribeAlertManagerDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAlertManagerDefinitionResponse](src/AmazonManagedPrometheus/Models/DescribeAlertManagerDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DescribeAlertManagerDefinitionError](src/AmazonManagedPrometheus/Errors/DescribeAlertManagerDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeLoggingConfigurationResponse&gt; DescribeLoggingConfiguration2(DescribeLoggingConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns complete information about the current rules and alerting logging configuration of the workspace. These logging configurations are only for rules and alerting logs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.DescribeLoggingConfiguration2(new DescribeLoggingConfiguration2Request
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeLoggingConfigurationResponse
}
catch (ApiException<DescribeLoggingConfiguration2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLoggingConfiguration2Request](src/AmazonManagedPrometheus/Requests/Workspaces/DescribeLoggingConfiguration2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeLoggingConfigurationResponse](src/AmazonManagedPrometheus/Models/DescribeLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DescribeLoggingConfiguration2Error](src/AmazonManagedPrometheus/Errors/DescribeLoggingConfiguration2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeRuleGroupsNamespaceResponse&gt; DescribeRuleGroupsNamespace(DescribeRuleGroupsNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns complete information about one rule groups namespace. To retrieve a list of rule groups namespaces, use ListRuleGroupsNamespaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.DescribeRuleGroupsNamespace(new DescribeRuleGroupsNamespaceRequest
    {
        WorkspaceId = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DescribeRuleGroupsNamespaceResponse
}
catch (ApiException<DescribeRuleGroupsNamespaceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRuleGroupsNamespaceRequest](src/AmazonManagedPrometheus/Requests/Workspaces/DescribeRuleGroupsNamespaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeRuleGroupsNamespaceResponse](src/AmazonManagedPrometheus/Models/DescribeRuleGroupsNamespaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DescribeRuleGroupsNamespaceError](src/AmazonManagedPrometheus/Errors/DescribeRuleGroupsNamespaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeWorkspaceResponse&gt; DescribeWorkspace(DescribeWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about an existing workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.DescribeWorkspace(new DescribeWorkspaceRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeWorkspaceResponse
}
catch (ApiException<DescribeWorkspaceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeWorkspaceRequest](src/AmazonManagedPrometheus/Requests/Workspaces/DescribeWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeWorkspaceResponse](src/AmazonManagedPrometheus/Models/DescribeWorkspaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[DescribeWorkspaceError](src/AmazonManagedPrometheus/Errors/DescribeWorkspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRuleGroupsNamespacesResponse&gt; ListRuleGroupsNamespaces(ListRuleGroupsNamespacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of rule groups namespaces in a workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.ListRuleGroupsNamespaces(new ListRuleGroupsNamespacesRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type ListRuleGroupsNamespacesResponse
}
catch (ApiException<ListRuleGroupsNamespacesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRuleGroupsNamespacesRequest](src/AmazonManagedPrometheus/Requests/Workspaces/ListRuleGroupsNamespacesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRuleGroupsNamespacesResponse](src/AmazonManagedPrometheus/Models/ListRuleGroupsNamespacesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[ListRuleGroupsNamespacesError](src/AmazonManagedPrometheus/Errors/ListRuleGroupsNamespacesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWorkspacesResponse&gt; ListWorkspaces(ListWorkspacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the Amazon Managed Service for Prometheus workspaces in your account. This includes workspaces being created or deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.ListWorkspaces(new ListWorkspacesRequest());
    // TODO: Handle 'response' of type ListWorkspacesResponse
}
catch (ApiException<ListWorkspacesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWorkspacesRequest](src/AmazonManagedPrometheus/Requests/Workspaces/ListWorkspacesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWorkspacesResponse](src/AmazonManagedPrometheus/Models/ListWorkspacesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[ListWorkspacesError](src/AmazonManagedPrometheus/Errors/ListWorkspacesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutAlertManagerDefinitionResponse&gt; PutAlertManagerDefinition(PutAlertManagerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing alert manager definition in a workspace. If the workspace does not already have an alert manager definition, don't use this operation to create it. Instead, use CreateAlertManagerDefinition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.PutAlertManagerDefinition(new PutAlertManagerDefinitionRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type PutAlertManagerDefinitionResponse
}
catch (ApiException<PutAlertManagerDefinitionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAlertManagerDefinitionRequest](src/AmazonManagedPrometheus/Requests/Workspaces/PutAlertManagerDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutAlertManagerDefinitionResponse](src/AmazonManagedPrometheus/Models/PutAlertManagerDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[PutAlertManagerDefinitionError](src/AmazonManagedPrometheus/Errors/PutAlertManagerDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutRuleGroupsNamespaceResponse&gt; PutRuleGroupsNamespace(PutRuleGroupsNamespaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing rule groups namespace within a workspace. A rule groups namespace is associated with exactly one rules file. A workspace can have multiple rule groups namespaces. The combined length of a rule group namespace and a rule group name cannot exceed 721 UTF-8 bytes. Use this operation only to update existing rule groups namespaces. To create a new rule groups namespace, use CreateRuleGroupsNamespace. You can't use this operation to add tags to an existing rule groups namespace. Instead, use TagResource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.PutRuleGroupsNamespace(new PutRuleGroupsNamespaceRequest
    {
        WorkspaceId = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type PutRuleGroupsNamespaceResponse
}
catch (ApiException<PutRuleGroupsNamespaceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutRuleGroupsNamespaceRequest](src/AmazonManagedPrometheus/Requests/Workspaces/PutRuleGroupsNamespaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutRuleGroupsNamespaceResponse](src/AmazonManagedPrometheus/Models/PutRuleGroupsNamespaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[PutRuleGroupsNamespaceError](src/AmazonManagedPrometheus/Errors/PutRuleGroupsNamespaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateLoggingConfigurationResponse&gt; UpdateLoggingConfiguration2(UpdateLoggingConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the log group ARN or the workspace ID of the current rules and alerting logging configuration. These logging configurations are only for rules and alerting logs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.UpdateLoggingConfiguration2(new UpdateLoggingConfiguration2Request
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateLoggingConfigurationResponse
}
catch (ApiException<UpdateLoggingConfiguration2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLoggingConfiguration2Request](src/AmazonManagedPrometheus/Requests/Workspaces/UpdateLoggingConfiguration2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateLoggingConfigurationResponse](src/AmazonManagedPrometheus/Models/UpdateLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[UpdateLoggingConfiguration2Error](src/AmazonManagedPrometheus/Errors/UpdateLoggingConfiguration2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateWorkspaceAlias(UpdateWorkspaceAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the alias of an existing workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workspaces.UpdateWorkspaceAlias(new UpdateWorkspaceAliasRequest
    {
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateWorkspaceAliasError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWorkspaceAliasRequest](src/AmazonManagedPrometheus/Requests/Workspaces/UpdateWorkspaceAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonManagedPrometheus/Core/Exceptions/ApiException.cs)&lt;[UpdateWorkspaceAliasError](src/AmazonManagedPrometheus/Errors/UpdateWorkspaceAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

