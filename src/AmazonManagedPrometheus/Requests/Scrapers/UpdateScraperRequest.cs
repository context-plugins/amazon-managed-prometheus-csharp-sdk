using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.Scrapers;

/// <summary>
/// The inputs of the UpdateScraper operation.
/// </summary>
public sealed record UpdateScraperRequest
{
    /// <summary>
    /// The ID of the scraper to update.
    /// </summary>
    public required string ScraperId { get; init; }

    public ScrapersRequestUpdateScraper? Body { get; init; }
}
