using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Extensions;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record WorkspacesConfigurationRequest
{
    /// <summary>
    /// You can include a token in your operation to make it an idempotent opeartion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// This is an array of structures, where each structure defines a label set for the workspace, and defines the active time series limit for each of those label sets. Each label name in a label set must be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limitsPerLabelSet")]
    public IReadOnlyList<LimitsPerLabelSet>? LimitsPerLabelSet { get; init; }

    /// <summary>
    /// Specifies how many days that metrics will be retained in the workspace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retentionPeriodInDays")]
    public int? RetentionPeriodInDays { get; init; }

    /// <summary>
    /// Specifies the time window in seconds for accepting out of order samples. Out of order samples older than this window are rejected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outOfOrderTimeWindowInSeconds")]
    public int? OutOfOrderTimeWindowInSeconds { get; init; }

    /// <summary>
    /// Specifies the duration in seconds to offset rule evaluation queries into the past. This allows ingested samples to be available before rule evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleQueryOffsetInSeconds")]
    public int? RuleQueryOffsetInSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WorkspacesConfigurationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && LimitsPerLabelSet.ValueEquals(other.LimitsPerLabelSet)
            && RetentionPeriodInDays.ValueEquals(other.RetentionPeriodInDays)
            && OutOfOrderTimeWindowInSeconds.ValueEquals(other.OutOfOrderTimeWindowInSeconds)
            && RuleQueryOffsetInSeconds.ValueEquals(other.RuleQueryOffsetInSeconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(LimitsPerLabelSet);
        hash.AddValue(RetentionPeriodInDays);
        hash.AddValue(OutOfOrderTimeWindowInSeconds);
        hash.AddValue(RuleQueryOffsetInSeconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
