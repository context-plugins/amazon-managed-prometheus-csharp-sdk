using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Extensions;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record DescribeScraperLoggingConfigurationResponse
{
    [JsonPropertyName("status")]
    public required ScraperLoggingConfigurationStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the scraper.
    /// </summary>
    [JsonPropertyName("scraperId")]
    public required string ScraperId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("loggingDestination")]
    public required ScraperLoggingDestination LoggingDestination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of scraper components configured for logging.
    /// </summary>
    [JsonPropertyName("scraperComponents")]
    public required IReadOnlyList<ScraperComponent> ScraperComponents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time when the logging configuration was last modified.
    /// </summary>
    [JsonPropertyName("modifiedAt")]
    public required string ModifiedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeScraperLoggingConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && ScraperId.ValueEquals(other.ScraperId)
            && LoggingDestination.ValueEquals(other.LoggingDestination)
            && ScraperComponents.ValueEquals(other.ScraperComponents)
            && ModifiedAt.ValueEquals(other.ModifiedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(ScraperId);
        hash.AddValue(LoggingDestination);
        hash.AddValue(ScraperComponents);
        hash.AddValue(ModifiedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
