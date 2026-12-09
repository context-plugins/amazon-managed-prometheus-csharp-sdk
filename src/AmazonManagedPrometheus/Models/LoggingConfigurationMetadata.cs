using System;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record LoggingConfigurationMetadata
{
    [JsonPropertyName("status")]
    public required LoggingConfigurationStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the workspace the logging configuration is for.
    /// </summary>
    [JsonPropertyName("workspace")]
    public required string Workspace
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The date and time that the logging configuration was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time that the logging configuration was most recently changed.
    /// </summary>
    [JsonPropertyName("modifiedAt")]
    public required string ModifiedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
