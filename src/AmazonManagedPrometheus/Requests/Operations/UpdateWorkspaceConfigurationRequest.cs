using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.Operations;

/// <summary>
/// The inputs of the UpdateWorkspaceConfiguration operation.
/// </summary>
public sealed record UpdateWorkspaceConfigurationRequest
{
    /// <summary>
    /// The ID of the workspace that you want to update. To find the IDs of your workspaces, use the ListWorkspaces operation.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesConfigurationRequest? Body { get; init; }
}
