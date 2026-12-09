namespace AmazonManagedPrometheus.Requests.LoggingApi;

/// <summary>
/// The inputs of the DescribeLoggingConfiguration operation.
/// </summary>
public sealed record DescribeLoggingConfigurationRequest
{
    /// <summary>
    /// The ID of the workspace to describe the logging configuration for.
    /// </summary>
    public required string WorkspaceId { get; init; }
}
