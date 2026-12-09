using System;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record DescribeAlertManagerDefinitionResponse
{
    [JsonPropertyName("alertManagerDefinition")]
    public required AlertManagerDefinitionDescription AlertManagerDefinition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
