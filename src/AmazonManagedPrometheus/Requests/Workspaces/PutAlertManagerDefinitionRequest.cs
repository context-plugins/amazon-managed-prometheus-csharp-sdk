using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the PutAlertManagerDefinition operation.
/// </summary>
public sealed record PutAlertManagerDefinitionRequest
{
    /// <summary>
    /// The ID of the workspace to update the alert manager definition in.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesAlertmanagerDefinitionRequestPutAlertManagerDefinition? Body { get; init; }
}
