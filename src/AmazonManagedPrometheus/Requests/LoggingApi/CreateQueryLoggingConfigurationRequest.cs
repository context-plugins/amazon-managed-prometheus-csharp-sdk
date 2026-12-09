using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.LoggingApi;

/// <summary>
/// The inputs of the CreateQueryLoggingConfiguration operation.
/// </summary>
public sealed record CreateQueryLoggingConfigurationRequest
{
    /// <summary>
    /// The ID of the workspace for which to create the query logging configuration.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesLoggingQueryRequest? Body { get; init; }
}
