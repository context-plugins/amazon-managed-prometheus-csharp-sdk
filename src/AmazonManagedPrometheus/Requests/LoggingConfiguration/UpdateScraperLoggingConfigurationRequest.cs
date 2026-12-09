using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.LoggingConfiguration;

/// <summary>
/// The inputs of the UpdateScraperLoggingConfiguration operation.
/// </summary>
public sealed record UpdateScraperLoggingConfigurationRequest
{
    /// <summary>
    /// The ID of the scraper whose logging configuration will be updated.
    /// </summary>
    public required string ScraperId { get; init; }

    public ScrapersLoggingConfigurationRequest? Body { get; init; }
}
