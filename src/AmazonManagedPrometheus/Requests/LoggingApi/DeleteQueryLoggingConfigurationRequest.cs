namespace AmazonManagedPrometheus.Requests.LoggingApi;

/// <summary>
/// The inputs of the DeleteQueryLoggingConfiguration operation.
/// </summary>
public sealed record DeleteQueryLoggingConfigurationRequest
{
    /// <summary>
    /// The ID of the workspace from which to delete the query logging configuration.
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// (Optional) A unique, case-sensitive identifier that you can provide to ensure the idempotency of the request.
    /// </summary>
    public string? ClientToken { get; init; }
}
