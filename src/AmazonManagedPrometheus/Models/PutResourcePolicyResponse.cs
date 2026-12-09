using System;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record PutResourcePolicyResponse
{
    /// <summary>
    /// The current status of the resource-based policy.
    /// </summary>
    [JsonPropertyName("policyStatus")]
    public required string PolicyStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision ID of the newly created or updated resource-based policy.
    /// </summary>
    [JsonPropertyName("revisionId")]
    public required string RevisionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
