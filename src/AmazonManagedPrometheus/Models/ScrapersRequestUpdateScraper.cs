using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Extensions;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record ScrapersRequestUpdateScraper
{
    /// <summary>
    /// The new alias of the scraper.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alias")]
    public string? Alias { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scrapeConfiguration")]
    public ScrapeConfiguration? ScrapeConfiguration { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destination")]
    public Destination? Destination { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleConfiguration")]
    public RoleConfiguration? RoleConfiguration { get; init; }

    /// <summary>
    /// A unique identifier that you can provide to ensure the idempotency of the request. Case-sensitive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The exporter configurations for the scraper. You can configure at most one exporter, for either an Amazon OpenSearch Service domain or an Amazon MSK cluster. If you don't specify a value, the existing exporter configuration remains unchanged. Specify an empty list to remove the exporter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exporters")]
    public IReadOnlyList<ExporterConfiguration>? Exporters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScrapersRequestUpdateScraper? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Alias.ValueEquals(other.Alias)
            && ScrapeConfiguration.ValueEquals(other.ScrapeConfiguration)
            && Destination.ValueEquals(other.Destination)
            && RoleConfiguration.ValueEquals(other.RoleConfiguration)
            && ClientToken.ValueEquals(other.ClientToken)
            && Exporters.ValueEquals(other.Exporters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Alias);
        hash.AddValue(ScrapeConfiguration);
        hash.AddValue(Destination);
        hash.AddValue(RoleConfiguration);
        hash.AddValue(ClientToken);
        hash.AddValue(Exporters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
