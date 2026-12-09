namespace AmazonManagedPrometheus.Requests.LoggingApi;

/// <summary>
/// The inputs of the DescribeQueryLoggingConfiguration operation.
/// </summary>
public sealed record DescribeQueryLoggingConfigurationRequest
{
    /// <summary>
    /// The ID of the workspace for which to retrieve the query logging configuration.
    /// </summary>
    public required string WorkspaceId { get; init; }
}
