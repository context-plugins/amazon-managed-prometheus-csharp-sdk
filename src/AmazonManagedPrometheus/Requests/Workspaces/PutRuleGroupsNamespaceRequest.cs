using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the PutRuleGroupsNamespace operation.
/// </summary>
public sealed record PutRuleGroupsNamespaceRequest
{
    /// <summary>
    /// The ID of the workspace where you are updating the rule groups namespace.
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// The name of the rule groups namespace that you are updating.
    /// </summary>
    public required string Name { get; init; }

    public WorkspacesRulegroupsnamespacesRequestPutRuleGroupsNamespace? Body { get; init; }
}
