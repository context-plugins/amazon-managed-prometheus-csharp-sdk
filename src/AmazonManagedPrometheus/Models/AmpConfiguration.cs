using System;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record AmpConfiguration
{
    /// <summary>
    /// ARN of the Amazon Managed Service for Prometheus workspace.
    /// </summary>
    [JsonPropertyName("workspaceArn")]
    public required string WorkspaceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
