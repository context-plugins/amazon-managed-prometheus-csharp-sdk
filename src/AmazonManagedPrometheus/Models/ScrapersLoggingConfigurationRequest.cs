using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Extensions;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record ScrapersLoggingConfigurationRequest
{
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
    /// The list of scraper components to configure for logging.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scraperComponents")]
    public IReadOnlyList<ScraperComponent>? ScraperComponents { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScrapersLoggingConfigurationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LoggingDestination.ValueEquals(other.LoggingDestination)
            && ScraperComponents.ValueEquals(other.ScraperComponents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LoggingDestination);
        hash.AddValue(ScraperComponents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
