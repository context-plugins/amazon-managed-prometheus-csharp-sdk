using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Extensions;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record AnomalyDetectorDescription
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the anomaly detector.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the anomaly detector.
    /// </summary>
    [JsonPropertyName("anomalyDetectorId")]
    public required string AnomalyDetectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user-friendly name of the anomaly detector.
    /// </summary>
    [JsonPropertyName("alias")]
    public required string Alias
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The frequency, in seconds, at which the anomaly detector evaluates metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluationIntervalInSeconds")]
    public int? EvaluationIntervalInSeconds { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missingDataAction")]
    public AnomalyDetectorMissingDataAction? MissingDataAction { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configuration")]
    public AnomalyDetectorConfiguration? Configuration { get; init; }

    /// <summary>
    /// The Amazon Managed Service for Prometheus metric labels associated with the anomaly detector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labels")]
    public IReadOnlyDictionary<string, string>? Labels
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("status")]
    public required AnomalyDetectorStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the anomaly detector was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the anomaly detector was last modified.
    /// </summary>
    [JsonPropertyName("modifiedAt")]
    public required string ModifiedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags applied to the anomaly detector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnomalyDetectorDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && AnomalyDetectorId.ValueEquals(other.AnomalyDetectorId)
            && Alias.ValueEquals(other.Alias)
            && EvaluationIntervalInSeconds.ValueEquals(other.EvaluationIntervalInSeconds)
            && MissingDataAction.ValueEquals(other.MissingDataAction)
            && Configuration.ValueEquals(other.Configuration)
            && Labels.ValueEquals(other.Labels)
            && Status.ValueEquals(other.Status)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ModifiedAt.ValueEquals(other.ModifiedAt)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(AnomalyDetectorId);
        hash.AddValue(Alias);
        hash.AddValue(EvaluationIntervalInSeconds);
        hash.AddValue(MissingDataAction);
        hash.AddValue(Configuration);
        hash.AddValue(Labels);
        hash.AddValue(Status);
        hash.AddValue(CreatedAt);
        hash.AddValue(ModifiedAt);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
