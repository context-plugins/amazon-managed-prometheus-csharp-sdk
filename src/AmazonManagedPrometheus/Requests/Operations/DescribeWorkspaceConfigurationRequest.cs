namespace AmazonManagedPrometheus.Requests.Operations;

/// <summary>
/// The inputs of the DescribeWorkspaceConfiguration operation.
/// </summary>
public sealed record DescribeWorkspaceConfigurationRequest
{
    /// <summary>
    /// The ID of the workspace that you want to retrieve information for. To find the IDs of your workspaces, use the ListWorkspaces operation.
    /// </summary>
    public required string WorkspaceId { get; init; }
}
