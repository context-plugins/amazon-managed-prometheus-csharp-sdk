namespace AmazonManagedPrometheus.Requests.LoggingConfiguration;

/// <summary>
/// The inputs of the DescribeScraperLoggingConfiguration operation.
/// </summary>
public sealed record DescribeScraperLoggingConfigurationRequest
{
    /// <summary>
    /// The ID of the scraper whose logging configuration will be described.
    /// </summary>
    public required string ScraperId { get; init; }
}
