using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Extensions;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record ScraperDescription
{
    /// <summary>
    /// (Optional) A name associated with the scraper.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alias")]
    public string? Alias { get; init; }

    /// <summary>
    /// The ID of the scraper. For example, s-example1-1234-abcd-5678-ef9012abcd34.
    /// </summary>
    [JsonPropertyName("scraperId")]
    public required string ScraperId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the scraper. For example, arn:aws:aps:&amp;lt;region&amp;gt;:123456798012:scraper/s-example1-1234-abcd-5678-ef9012abcd34.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that provides permissions for the scraper to discover and collect metrics on your behalf. For example, arn:aws:iam::123456789012:role/service-role/AmazonGrafanaServiceRole-12example.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required ScraperStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time that the scraper was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time that the scraper was last modified.
    /// </summary>
    [JsonPropertyName("lastModifiedAt")]
    public required string LastModifiedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// (Optional) The list of tag keys and values associated with the scraper.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// If there is a failure, the reason for the failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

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
    /// The exporter configurations for the scraper, if configured. The list contains at most one configuration, for either an Amazon OpenSearch Service domain or an Amazon MSK cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exporters")]
    public IReadOnlyList<ExporterConfiguration>? Exporters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScraperDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Alias.ValueEquals(other.Alias)
            && ScraperId.ValueEquals(other.ScraperId)
            && Arn.ValueEquals(other.Arn)
            && RoleArn.ValueEquals(other.RoleArn)
            && Status.ValueEquals(other.Status)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastModifiedAt.ValueEquals(other.LastModifiedAt)
            && Tags.ValueEquals(other.Tags)
            && StatusReason.ValueEquals(other.StatusReason)
            && ScrapeConfiguration.ValueEquals(other.ScrapeConfiguration)
            && Source.ValueEquals(other.Source)
            && Destination.ValueEquals(other.Destination)
            && RoleConfiguration.ValueEquals(other.RoleConfiguration)
            && Exporters.ValueEquals(other.Exporters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Alias);
        hash.AddValue(ScraperId);
        hash.AddValue(Arn);
        hash.AddValue(RoleArn);
        hash.AddValue(Status);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastModifiedAt);
        hash.AddValue(Tags);
        hash.AddValue(StatusReason);
        hash.AddValue(ScrapeConfiguration);
        hash.AddValue(Source);
        hash.AddValue(Destination);
        hash.AddValue(RoleConfiguration);
        hash.AddValue(Exporters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
