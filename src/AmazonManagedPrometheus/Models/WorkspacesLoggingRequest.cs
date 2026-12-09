using System;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record WorkspacesLoggingRequest
{
    /// <summary>
    /// The ARN of the CloudWatch log group to which the vended log data will be published. This log group must exist prior to calling this operation.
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
