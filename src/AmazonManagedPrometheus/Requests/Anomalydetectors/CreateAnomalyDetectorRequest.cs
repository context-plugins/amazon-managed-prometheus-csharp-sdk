using AmazonManagedPrometheus.Models;

namespace AmazonManagedPrometheus.Requests.Anomalydetectors;

/// <summary>
/// The inputs of the CreateAnomalyDetector operation.
/// </summary>
public sealed record CreateAnomalyDetectorRequest
{
    /// <summary>
    /// The identifier of the workspace where the anomaly detector will be created.
    /// </summary>
    public required string WorkspaceId { get; init; }

    public WorkspacesAnomalydetectorsRequest? Body { get; init; }
}
