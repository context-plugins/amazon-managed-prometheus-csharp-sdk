namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the DescribeRuleGroupsNamespace operation.
/// </summary>
public sealed record DescribeRuleGroupsNamespaceRequest
{
    /// <summary>
    /// The ID of the workspace containing the rule groups namespace.
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// The name of the rule groups namespace that you want information for.
    /// </summary>
    public required string Name { get; init; }
}
