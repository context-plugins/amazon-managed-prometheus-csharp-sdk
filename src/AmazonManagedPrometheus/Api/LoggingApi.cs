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
using AmazonManagedPrometheus.Requests.LoggingApi;

namespace AmazonManagedPrometheus.Api;

public sealed class LoggingApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LoggingApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Logging Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateLoggingConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateLoggingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The CreateLoggingConfiguration operation creates rules and alerting logging configuration for the workspace. Use this operation to set the CloudWatch log group to which the logs will be published to. These logging configurations are only for rules and alerting logs.
    /// </remarks>
    public Task<CreateLoggingConfigurationResponse> CreateLoggingConfiguration(CreateLoggingConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/logging"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateLoggingConfigurationResponse>(),
            CreateLoggingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Query Logging Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateQueryLoggingConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateQueryLoggingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a query logging configuration for the specified workspace. This operation enables logging of queries that exceed the specified QSP threshold.
    /// </remarks>
    public Task<CreateQueryLoggingConfigurationResponse> CreateQueryLoggingConfiguration(CreateQueryLoggingConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/logging/query"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateQueryLoggingConfigurationResponse>(),
            CreateQueryLoggingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Logging Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteLoggingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the rules and alerting logging configuration for a workspace. These logging configurations are only for rules and alerting logs.
    /// </remarks>
    public Task<string> DeleteLoggingConfiguration(DeleteLoggingConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/logging"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteLoggingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Query Logging Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteQueryLoggingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the query logging configuration for the specified workspace.
    /// </remarks>
    public Task<string> DeleteQueryLoggingConfiguration(DeleteQueryLoggingConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/logging/query"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteQueryLoggingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Logging Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeLoggingConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeLoggingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns complete information about the current rules and alerting logging configuration of the workspace. These logging configurations are only for rules and alerting logs.
    /// </remarks>
    public Task<DescribeLoggingConfigurationResponse> DescribeLoggingConfiguration(DescribeLoggingConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/logging"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeLoggingConfigurationResponse>(),
            DescribeLoggingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Query Logging Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeQueryLoggingConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeQueryLoggingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the details of the query logging configuration for the specified workspace.
    /// </remarks>
    public Task<DescribeQueryLoggingConfigurationResponse> DescribeQueryLoggingConfiguration(DescribeQueryLoggingConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/logging/query"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeQueryLoggingConfigurationResponse>(),
            DescribeQueryLoggingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Logging Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateLoggingConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateLoggingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the log group ARN or the workspace ID of the current rules and alerting logging configuration. These logging configurations are only for rules and alerting logs.
    /// </remarks>
    public Task<UpdateLoggingConfigurationResponse> UpdateLoggingConfiguration(UpdateLoggingConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/logging"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateLoggingConfigurationResponse>(),
            UpdateLoggingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Query Logging Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateQueryLoggingConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateQueryLoggingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the query logging configuration for the specified workspace.
    /// </remarks>
    public Task<UpdateQueryLoggingConfigurationResponse> UpdateQueryLoggingConfiguration(UpdateQueryLoggingConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/logging/query"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateQueryLoggingConfigurationResponse>(),
            UpdateQueryLoggingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
