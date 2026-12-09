using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.LoggingApi;

/// <summary>
/// The inputs of the UpdateQueryLoggingConfiguration operation.
/// </summary>
public sealed record UpdateQueryLoggingConfigurationRequest
{
    /// <summary>
    /// The ID of the workspace for which to update the query logging configuration.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesLoggingQueryRequest? Body { get; init; }
}
