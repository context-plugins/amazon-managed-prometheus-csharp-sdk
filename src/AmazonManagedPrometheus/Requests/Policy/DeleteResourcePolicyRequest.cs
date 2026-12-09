namespace AmazonManagedPrometheus.Requests.Policy;

/// <summary>
/// The inputs of the DeleteResourcePolicy operation.
/// </summary>
public sealed record DeleteResourcePolicyRequest
{
    /// <summary>
    /// The ID of the workspace from which to delete the resource-based policy.
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the request is safe to retry (idempotent).
    /// </summary>
    public string? ClientToken { get; init; }

    /// <summary>
    /// The revision ID of the policy to delete. Use this parameter to ensure that you are deleting the correct version of the policy.
    /// </summary>
    public string? RevisionId { get; init; }
}
