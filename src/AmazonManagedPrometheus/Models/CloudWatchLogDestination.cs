using System;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record CloudWatchLogDestination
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
