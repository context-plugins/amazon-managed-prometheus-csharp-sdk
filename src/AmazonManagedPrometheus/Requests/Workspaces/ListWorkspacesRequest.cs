namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the ListWorkspaces operation.
/// </summary>
public sealed record ListWorkspacesRequest
{
    /// <summary>
    /// The token for the next set of items to return. You receive this token from a previous call, and use it to get the next page of results. The other parameters must be the same as the initial call. For example, if your initial request has maxResults of 10, and there are 12 workspaces to return, then your initial request will return 10 and a nextToken. Using the next token in a subsequent call will return the remaining 2 workspaces.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// If this is included, it filters the results to only the workspaces with names that start with the value that you specify here. Amazon Managed Service for Prometheus will automatically strip any blank spaces from the beginning and end of the alias that you specify.
    /// </summary>
    public string? Alias { get; init; }

    /// <summary>
    /// The maximum number of workspaces to return per request. The default is 100.
    /// </summary>
    public int? MaxResults { get; init; }
}
