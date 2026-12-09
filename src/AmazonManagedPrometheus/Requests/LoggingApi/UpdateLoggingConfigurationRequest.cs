using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.LoggingApi;

/// <summary>
/// The inputs of the UpdateLoggingConfiguration operation.
/// </summary>
public sealed record UpdateLoggingConfigurationRequest
{
    /// <summary>
    /// The ID of the workspace to update the logging configuration for.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesLoggingRequestUpdateLoggingConfiguration? Body { get; init; }
}
