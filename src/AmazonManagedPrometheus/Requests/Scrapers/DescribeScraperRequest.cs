namespace AmazonManagedPrometheus.Requests.Scrapers;

/// <summary>
/// The inputs of the DescribeScraper operation.
/// </summary>
public sealed record DescribeScraperRequest
{
    /// <summary>
    /// The ID of the scraper to describe.
    /// </summary>
    public required string ScraperId { get; init; }
}
