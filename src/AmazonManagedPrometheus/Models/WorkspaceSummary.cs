using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Extensions;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record WorkspaceSummary
{
    /// <summary>
    /// The unique ID for the workspace.
    /// </summary>
    [JsonPropertyName("workspaceId")]
    public required string WorkspaceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The alias that is assigned to this workspace to help identify it. It does not need to be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alias")]
    public string? Alias { get; init; }

    /// <summary>
    /// The ARN of the workspace.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required WorkspaceStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time that the workspace was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of tag keys and values that are associated with the workspace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// (optional) If the workspace was created with a customer managed KMS key, the ARN for the key used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WorkspaceSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WorkspaceId.ValueEquals(other.WorkspaceId)
            && Alias.ValueEquals(other.Alias)
            && Arn.ValueEquals(other.Arn)
            && Status.ValueEquals(other.Status)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Tags.ValueEquals(other.Tags)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WorkspaceId);
        hash.AddValue(Alias);
        hash.AddValue(Arn);
        hash.AddValue(Status);
        hash.AddValue(CreatedAt);
        hash.AddValue(Tags);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
