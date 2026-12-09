using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.Anomalydetectors;

/// <summary>
/// The inputs of the PutAnomalyDetector operation.
/// </summary>
public sealed record PutAnomalyDetectorRequest
{
    /// <summary>
    /// The identifier of the workspace containing the anomaly detector to update.
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// The identifier of the anomaly detector to update.
    /// </summary>
    public required string AnomalyDetectorId { get; init; }

    public WorkspacesAnomalydetectorsRequestPutAnomalyDetector? Body { get; init; }
}
