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
using AmazonManagedPrometheus.Requests.LoggingConfiguration;

namespace AmazonManagedPrometheus.Api;

public sealed class LoggingConfiguration
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LoggingConfiguration(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Scraper Logging Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteScraperLoggingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the logging configuration for a Amazon Managed Service for Prometheus scraper.
    /// </remarks>
    public Task<string> DeleteScraperLoggingConfiguration(DeleteScraperLoggingConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scrapers/{scraperId}/logging-configuration"),
            [new TemplateParam("scraperId", request.ScraperId)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteScraperLoggingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Scraper Logging Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeScraperLoggingConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeScraperLoggingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the logging configuration for a Amazon Managed Service for Prometheus scraper.
    /// </remarks>
    public Task<DescribeScraperLoggingConfigurationResponse> DescribeScraperLoggingConfiguration(DescribeScraperLoggingConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scrapers/{scraperId}/logging-configuration"),
            [new TemplateParam("scraperId", request.ScraperId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeScraperLoggingConfigurationResponse>(),
            DescribeScraperLoggingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Scraper Logging Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateScraperLoggingConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateScraperLoggingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the logging configuration for a Amazon Managed Service for Prometheus scraper.
    /// </remarks>
    public Task<UpdateScraperLoggingConfigurationResponse> UpdateScraperLoggingConfiguration(UpdateScraperLoggingConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scrapers/{scraperId}/logging-configuration"),
            [new TemplateParam("scraperId", request.ScraperId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateScraperLoggingConfigurationResponse>(),
            UpdateScraperLoggingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
