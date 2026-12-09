using System;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Models;
using AmazonManagedPrometheus.Models.Enums;

namespace AmazonManagedPrometheus.Models;

public record AnomalyDetectorStatus
{
    /// <summary>
    /// The status code of the anomaly detector.
    /// </summary>
    [JsonPropertyName("statusCode")]
    public required StatusCode StatusCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the current status of the anomaly detector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
