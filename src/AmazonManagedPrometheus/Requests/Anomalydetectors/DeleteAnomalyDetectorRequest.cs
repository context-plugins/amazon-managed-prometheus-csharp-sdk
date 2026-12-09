namespace AmazonManagedPrometheus.Requests.Anomalydetectors;

/// <summary>
/// The inputs of the DeleteAnomalyDetector operation.
/// </summary>
public sealed record DeleteAnomalyDetectorRequest
{
    /// <summary>
    /// The identifier of the workspace containing the anomaly detector to delete.
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// The identifier of the anomaly detector to delete.
    /// </summary>
    public required string AnomalyDetectorId { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request.
    /// </summary>
    public string? ClientToken { get; init; }
}
