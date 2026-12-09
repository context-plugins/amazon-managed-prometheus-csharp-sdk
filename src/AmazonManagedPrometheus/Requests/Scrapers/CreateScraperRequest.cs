using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.Scrapers;

/// <summary>
/// The inputs of the CreateScraper operation.
/// </summary>
public sealed record CreateScraperRequest
{
    public ScrapersRequest? Body { get; init; }
}
