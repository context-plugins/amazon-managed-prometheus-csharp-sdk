using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.LoggingApi;

/// <summary>
/// The inputs of the CreateLoggingConfiguration operation.
/// </summary>
public sealed record CreateLoggingConfigurationRequest
{
    /// <summary>
    /// The ID of the workspace to create the logging configuration for.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesLoggingRequest? Body { get; init; }
}
