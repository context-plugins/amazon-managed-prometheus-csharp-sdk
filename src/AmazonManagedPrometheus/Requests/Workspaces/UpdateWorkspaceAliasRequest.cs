using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the UpdateWorkspaceAlias operation.
/// </summary>
public sealed record UpdateWorkspaceAliasRequest
{
    /// <summary>
    /// The ID of the workspace to update.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesAliasRequest? Body { get; init; }
}
