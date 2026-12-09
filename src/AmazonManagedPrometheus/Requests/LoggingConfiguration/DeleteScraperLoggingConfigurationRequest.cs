namespace AmazonManagedPrometheus.Requests.LoggingConfiguration;

/// <summary>
/// The inputs of the DeleteScraperLoggingConfiguration operation.
/// </summary>
public sealed record DeleteScraperLoggingConfigurationRequest
{
    /// <summary>
    /// The ID of the scraper whose logging configuration will be deleted.
    /// </summary>
    public required string ScraperId { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the request is processed exactly once.
    /// </summary>
    public string? ClientToken { get; init; }
}
