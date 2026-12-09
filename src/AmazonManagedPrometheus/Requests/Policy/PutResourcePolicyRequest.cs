using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.Policy;

/// <summary>
/// The inputs of the PutResourcePolicy operation.
/// </summary>
public sealed record PutResourcePolicyRequest
{
    /// <summary>
    /// The ID of the workspace to attach the resource-based policy to.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesPolicyRequest? Body { get; init; }
}
