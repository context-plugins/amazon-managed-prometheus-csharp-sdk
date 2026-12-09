using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.Workspaces;

/// <summary>
/// The inputs of the UpdateLoggingConfiguration2 operation.
/// </summary>
public sealed record UpdateLoggingConfiguration2Request
{
    /// <summary>
    /// The ID of the workspace to update the logging configuration for.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesLoggingRequestUpdateLoggingConfiguration? Body { get; init; }
}
