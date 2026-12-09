using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the CreateLoggingConfiguration2 operation.
/// </summary>
public sealed record CreateLoggingConfiguration2Request
{
    /// <summary>
    /// The ID of the workspace to create the logging configuration for.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesLoggingRequest? Body { get; init; }
}
