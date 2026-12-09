namespace AmazonManagedPrometheus.Requests.Policy;

/// <summary>
/// The inputs of the DescribeResourcePolicy operation.
/// </summary>
public sealed record DescribeResourcePolicyRequest
{
    /// <summary>
    /// The ID of the workspace to describe the resource-based policy for.
    /// </summary>
    public required string WorkspaceId { get; init; }
}
