namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the DescribeWorkspace operation.
/// </summary>
public sealed record DescribeWorkspaceRequest
{
    /// <summary>
    /// The ID of the workspace to describe.
    /// </summary>
    public required string WorkspaceId { get; init; }
}
