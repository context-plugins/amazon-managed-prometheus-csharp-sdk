using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the CreateRuleGroupsNamespace operation.
/// </summary>
public sealed record CreateRuleGroupsNamespaceRequest
{
    /// <summary>
    /// The ID of the workspace to add the rule groups namespace.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesRulegroupsnamespacesRequest? Body { get; init; }
}
