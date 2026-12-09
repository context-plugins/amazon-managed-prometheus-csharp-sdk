using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the CreateWorkspace operation.
/// </summary>
public sealed record CreateWorkspaceRequest
{
    public WorkspacesRequest? Body { get; init; }
}
