using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonManagedPrometheus.Core;
using AmazonManagedPrometheus.Core.Exceptions;
using AmazonManagedPrometheus.Core.Models;
using AmazonManagedPrometheus.Core.Request;
using AmazonManagedPrometheus.Core.Response;
using AmazonManagedPrometheus.Errors;
using AmazonManagedPrometheus.Models;
using AmazonManagedPrometheus.Requests.Anomalydetectors;

namespace AmazonManagedPrometheus.Api;

public sealed class Anomalydetectors
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Anomalydetectors(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Anomaly Detector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAnomalyDetectorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAnomalyDetectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an anomaly detector within a workspace using the Random Cut Forest algorithm for time-series analysis. The anomaly detector analyzes Amazon Managed Service for Prometheus metrics to identify unusual patterns and behaviors.
    /// </remarks>
    public Task<CreateAnomalyDetectorResponse> CreateAnomalyDetector(CreateAnomalyDetectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/anomalydetectors"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAnomalyDetectorResponse>(),
            CreateAnomalyDetectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Anomaly Detector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAnomalyDetectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes an anomaly detector from a workspace. This operation is idempotent.
    /// </remarks>
    public Task<string> DeleteAnomalyDetector(DeleteAnomalyDetectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/anomalydetectors/{anomalyDetectorId}"),
            [
                new TemplateParam("workspaceId", request.WorkspaceId),
                new TemplateParam("anomalyDetectorId", request.AnomalyDetectorId),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteAnomalyDetectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Anomaly Detector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeAnomalyDetectorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAnomalyDetectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information about a specific anomaly detector, including its status and configuration.
    /// </remarks>
    public Task<DescribeAnomalyDetectorResponse> DescribeAnomalyDetector(DescribeAnomalyDetectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/anomalydetectors/{anomalyDetectorId}"),
            [
                new TemplateParam("workspaceId", request.WorkspaceId),
                new TemplateParam("anomalyDetectorId", request.AnomalyDetectorId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAnomalyDetectorResponse>(),
            DescribeAnomalyDetectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Anomaly Detectors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAnomalyDetectorsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAnomalyDetectorsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of anomaly detectors for a workspace with optional filtering by alias.
    /// </remarks>
    public Task<ListAnomalyDetectorsResponse> ListAnomalyDetectors(ListAnomalyDetectorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/anomalydetectors"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [
                new Param("alias", request.Alias),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAnomalyDetectorsResponse>(),
            ListAnomalyDetectorsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Anomaly Detector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutAnomalyDetectorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutAnomalyDetectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// When you call PutAnomalyDetector, the operation creates a new anomaly detector if one doesn't exist, or updates an existing one. Each call to this operation triggers a complete retraining of the detector, which includes querying the minimum required samples and backfilling the detector with historical data. This process occurs regardless of whether you're making a minor change like updating the evaluation interval or making more substantial modifications. The operation serves as the single method for creating, updating, and retraining anomaly detectors.
    /// </remarks>
    public Task<PutAnomalyDetectorResponse> PutAnomalyDetector(PutAnomalyDetectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/anomalydetectors/{anomalyDetectorId}"),
            [
                new TemplateParam("workspaceId", request.WorkspaceId),
                new TemplateParam("anomalyDetectorId", request.AnomalyDetectorId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutAnomalyDetectorResponse>(),
            PutAnomalyDetectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
