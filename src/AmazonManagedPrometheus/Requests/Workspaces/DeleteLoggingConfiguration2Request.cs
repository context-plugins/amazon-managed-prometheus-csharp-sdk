namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the DeleteLoggingConfiguration2 operation.
/// </summary>
public sealed record DeleteLoggingConfiguration2Request
{
    /// <summary>
    /// The ID of the workspace containing the logging configuration to delete.
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// A unique identifier that you can provide to ensure the idempotency of the request. Case-sensitive.
    /// </summary>
    public string? ClientToken { get; init; }
}
