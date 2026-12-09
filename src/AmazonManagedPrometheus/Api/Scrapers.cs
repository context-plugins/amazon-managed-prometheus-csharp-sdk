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
using AmazonManagedPrometheus.Requests.Scrapers;

namespace AmazonManagedPrometheus.Api;

public sealed class Scrapers
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Scrapers(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Scraper
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateScraperResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateScraperError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a scraper to collect metrics from Prometheus-compatible sources. The scraper sends the collected metrics to Amazon Managed Service for Prometheus workspaces or CloudWatch datasets. You can configure scrapers to collect metrics from Amazon EKS clusters, Amazon MSK clusters, or from VPC-based sources that support DNS-based service discovery. Scrapers are flexible. You can configure a scraper to control which metrics to collect, the frequency of collection, which transformations to apply to the metrics, and more. An IAM role will be created for you that Amazon Managed Service for Prometheus uses to access the metrics in your source. You must configure this role with a policy that allows it to scrape metrics from your source. For Amazon EKS sources, see Configuring your Amazon EKS cluster in the Amazon Managed Service for Prometheus User Guide. For a Kafka exporter, grant this role access with a cluster policy on the Amazon MSK cluster instead. For details, see KafkaExporterConfiguration. The scrapeConfiguration parameter contains the base-64 encoded YAML configuration for the scraper. When creating a scraper, the service creates a Network Interface in each Availability Zone th
    /// </remarks>
    public Task<CreateScraperResponse> CreateScraper(CreateScraperRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scrapers"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateScraperResponse>(),
            CreateScraperError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Scraper
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteScraperResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteScraperError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The DeleteScraper operation deletes one scraper, and stops any metrics collection that the scraper performs.
    /// </remarks>
    public Task<DeleteScraperResponse> DeleteScraper(DeleteScraperRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scrapers/{scraperId}"),
            [new TemplateParam("scraperId", request.ScraperId)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteScraperResponse>(),
            DeleteScraperError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Scraper
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeScraperResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeScraperError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The DescribeScraper operation displays information about an existing scraper.
    /// </remarks>
    public Task<DescribeScraperResponse> DescribeScraper(DescribeScraperRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scrapers/{scraperId}"),
            [new TemplateParam("scraperId", request.ScraperId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeScraperResponse>(),
            DescribeScraperError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Scrapers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListScrapersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListScrapersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The ListScrapers operation lists all of the scrapers in your account. This includes scrapers being created or deleted. You can optionally filter the returned list.
    /// </remarks>
    public Task<ListScrapersResponse> ListScrapers(ListScrapersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scrapers"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListScrapersResponse>(),
            ListScrapersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Scraper
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateScraperResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateScraperError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing scraper. You can't use this function to update the source from which the scraper is collecting metrics. To change the source, delete the scraper and create a new one.
    /// </remarks>
    public Task<UpdateScraperResponse> UpdateScraper(UpdateScraperRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scrapers/{scraperId}"),
            [new TemplateParam("scraperId", request.ScraperId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateScraperResponse>(),
            UpdateScraperError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
