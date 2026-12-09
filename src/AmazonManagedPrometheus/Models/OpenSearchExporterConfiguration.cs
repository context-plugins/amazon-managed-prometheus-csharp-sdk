using System;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record OpenSearchExporterConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon OpenSearch Service domain.
    /// </summary>
    [JsonPropertyName("domainArn")]
    public required string DomainArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
