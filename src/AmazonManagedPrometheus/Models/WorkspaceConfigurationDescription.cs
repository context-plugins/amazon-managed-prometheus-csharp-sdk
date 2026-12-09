using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Extensions;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record WorkspaceConfigurationDescription
{
    [JsonPropertyName("status")]
    public required WorkspaceConfigurationStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This is an array of structures, where each structure displays one label sets for the workspace and the limits for that label set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limitsPerLabelSet")]
    public IReadOnlyList<LimitsPerLabelSet>? LimitsPerLabelSet { get; init; }

    /// <summary>
    /// This field displays how many days that metrics are retained in the workspace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retentionPeriodInDays")]
    public int? RetentionPeriodInDays { get; init; }

    /// <summary>
    /// This field displays the out of order time window in seconds for accepting out of order samples.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outOfOrderTimeWindowInSeconds")]
    public int? OutOfOrderTimeWindowInSeconds { get; init; }

    /// <summary>
    /// This field displays the duration in seconds that rule evaluation queries are offset into the past.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleQueryOffsetInSeconds")]
    public int? RuleQueryOffsetInSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WorkspaceConfigurationDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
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
        hash.AddValue(Status);
        hash.AddValue(LimitsPerLabelSet);
        hash.AddValue(RetentionPeriodInDays);
        hash.AddValue(OutOfOrderTimeWindowInSeconds);
        hash.AddValue(RuleQueryOffsetInSeconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
