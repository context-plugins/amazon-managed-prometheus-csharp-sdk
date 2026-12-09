namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the ListRuleGroupsNamespaces operation.
/// </summary>
public sealed record ListRuleGroupsNamespacesRequest
{
    /// <summary>
    /// The ID of the workspace containing the rule groups namespaces.
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// Use this parameter to filter the rule groups namespaces that are returned. Only the namespaces with names that begin with the value that you specify are returned.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The token for the next set of items to return. You receive this token from a previous call, and use it to get the next page of results. The other parameters must be the same as the initial call. For example, if your initial request has maxResults of 10, and there are 12 rule groups namespaces to return, then your initial request will return 10 and a nextToken. Using the next token in a subsequent call will return the remaining 2 namespaces.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. The default is 100.
    /// </summary>
    public int? MaxResults { get; init; }
}
