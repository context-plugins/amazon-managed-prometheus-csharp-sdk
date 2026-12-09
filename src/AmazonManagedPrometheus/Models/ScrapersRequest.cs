using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Extensions;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record ScrapersRequest
{
    /// <summary>
    /// (optional) An alias to associate with the scraper. This is for your use, and does not need to be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alias")]
    public string? Alias { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("scrapeConfiguration")]
    public required ScrapeConfiguration ScrapeConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("source")]
    public required Source Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("destination")]
    public required Destination Destination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleConfiguration")]
    public RoleConfiguration? RoleConfiguration { get; init; }

    /// <summary>
    /// (Optional) A unique, case-sensitive identifier that you can provide to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// (Optional) The list of tag keys and values to associate with the scraper.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The exporter configurations for the scraper. You can configure at most one exporter, for either an Amazon OpenSearch Service domain or an Amazon MSK cluster. If you don't specify a value, the scraper is created without an exporter configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exporters")]
    public IReadOnlyList<ExporterConfiguration>? Exporters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScrapersRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Alias.ValueEquals(other.Alias)
            && ScrapeConfiguration.ValueEquals(other.ScrapeConfiguration)
            && Source.ValueEquals(other.Source)
            && Destination.ValueEquals(other.Destination)
            && RoleConfiguration.ValueEquals(other.RoleConfiguration)
            && ClientToken.ValueEquals(other.ClientToken)
            && Tags.ValueEquals(other.Tags)
            && Exporters.ValueEquals(other.Exporters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Alias);
        hash.AddValue(ScrapeConfiguration);
        hash.AddValue(Source);
        hash.AddValue(Destination);
        hash.AddValue(RoleConfiguration);
        hash.AddValue(ClientToken);
        hash.AddValue(Tags);
        hash.AddValue(Exporters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
