namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the DescribeAlertManagerDefinition operation.
/// </summary>
public sealed record DescribeAlertManagerDefinitionRequest
{
    /// <summary>
    /// The ID of the workspace to retrieve the alert manager definition from.
    /// </summary>
    public required string WorkspaceId { get; init; }
}
