namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the DescribeLoggingConfiguration2 operation.
/// </summary>
public sealed record DescribeLoggingConfiguration2Request
{
    /// <summary>
    /// The ID of the workspace to describe the logging configuration for.
    /// </summary>
    public required string WorkspaceId { get; init; }
}
