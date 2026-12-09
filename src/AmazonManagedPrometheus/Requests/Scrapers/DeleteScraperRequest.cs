namespace AmazonManagedPrometheus.Requests.Scrapers;

/// <summary>
/// The inputs of the DeleteScraper operation.
/// </summary>
public sealed record DeleteScraperRequest
{
    /// <summary>
    /// The ID of the scraper to delete.
    /// </summary>
    public required string ScraperId { get; init; }

    /// <summary>
    /// (Optional) A unique, case-sensitive identifier that you can provide to ensure the idempotency of the request.
    /// </summary>
    public string? ClientToken { get; init; }
}
