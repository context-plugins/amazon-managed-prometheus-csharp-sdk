namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the DeleteWorkspace operation.
/// </summary>
public sealed record DeleteWorkspaceRequest
{
    /// <summary>
    /// The ID of the workspace to delete.
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// A unique identifier that you can provide to ensure the idempotency of the request. Case-sensitive.
    /// </summary>
    public string? ClientToken { get; init; }
}
