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
using AmazonManagedPrometheus.Requests.Operations;

namespace AmazonManagedPrometheus.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Workspace Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeWorkspaceConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeWorkspaceConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Use this operation to return information about the configuration of a workspace. The configuration details returned include workspace configuration status, label set limits, and retention period.
    /// </remarks>
    public Task<DescribeWorkspaceConfigurationResponse> DescribeWorkspaceConfiguration(DescribeWorkspaceConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/configuration"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeWorkspaceConfigurationResponse>(),
            DescribeWorkspaceConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Default Scraper Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDefaultScraperConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDefaultScraperConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The GetDefaultScraperConfiguration operation returns the default scraper configuration used when Amazon EKS creates a scraper for you.
    /// </remarks>
    public Task<GetDefaultScraperConfigurationResponse> GetDefaultScraperConfiguration(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scraperconfiguration"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDefaultScraperConfigurationResponse>(),
            GetDefaultScraperConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Workspace Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateWorkspaceConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWorkspaceConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Use this operation to create or update the label sets, label set limits, and retention period of a workspace. You must specify at least one of limitsPerLabelSet or retentionPeriodInDays for the request to be valid.
    /// </remarks>
    public Task<UpdateWorkspaceConfigurationResponse> UpdateWorkspaceConfiguration(UpdateWorkspaceConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/configuration"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateWorkspaceConfigurationResponse>(),
            UpdateWorkspaceConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
