using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the CreateAlertManagerDefinition operation.
/// </summary>
public sealed record CreateAlertManagerDefinitionRequest
{
    /// <summary>
    /// The ID of the workspace to add the alert manager definition to.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesAlertmanagerDefinitionRequest? Body { get; init; }
}
