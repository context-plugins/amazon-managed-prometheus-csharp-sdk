namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the DeleteRuleGroupsNamespace operation.
/// </summary>
public sealed record DeleteRuleGroupsNamespaceRequest
{
    /// <summary>
    /// The ID of the workspace containing the rule groups namespace and definition to delete.
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// The name of the rule groups namespace to delete.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// A unique identifier that you can provide to ensure the idempotency of the request. Case-sensitive.
    /// </summary>
    public string? ClientToken { get; init; }
}
