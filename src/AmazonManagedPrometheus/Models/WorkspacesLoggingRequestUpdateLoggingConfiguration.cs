using System;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record WorkspacesLoggingRequestUpdateLoggingConfiguration
{
    /// <summary>
    /// The ARN of the CloudWatch log group to which the vended log data will be published.
    /// </summary>
    [JsonPropertyName("logGroupArn")]
    public required string LogGroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier that you can provide to ensure the idempotency of the request. Case-sensitive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
