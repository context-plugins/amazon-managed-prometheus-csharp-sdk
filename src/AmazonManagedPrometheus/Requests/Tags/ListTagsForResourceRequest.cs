namespace AmazonManagedPrometheus.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The ARN of the resource to list tages for. Must be a workspace, scraper, or rule groups namespace resource.
    /// </summary>
    public required string ResourceArn { get; init; }
}
