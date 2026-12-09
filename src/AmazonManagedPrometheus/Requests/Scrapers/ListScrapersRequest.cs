namespace AmazonManagedPrometheus.Requests.Scrapers;

/// <summary>
/// The inputs of the ListScrapers operation.
/// </summary>
public sealed record ListScrapersRequest
{
    /// <summary>
    /// (Optional) The token for the next set of items to return. (You received this token from a previous call.)
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Optional) The maximum number of scrapers to return in one ListScrapers operation. The range is 1-1000. If you omit this parameter, the default of 100 is used.
    /// </summary>
    public int? MaxResults { get; init; }
}
