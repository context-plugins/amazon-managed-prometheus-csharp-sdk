using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AnomalyDetectorMissingDataAction
{
    /// <summary>
    /// Marks missing data points as anomalies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markAsAnomaly")]
    public bool? MarkAsAnomaly { get; init; }

    /// <summary>
    /// Skips evaluation when data is missing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("skip")]
    public bool? Skip { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
