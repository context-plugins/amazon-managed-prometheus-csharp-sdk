namespace AmazonManagedPrometheus.Requests.Anomalydetectors;

/// <summary>
/// The inputs of the DescribeAnomalyDetector operation.
/// </summary>
public sealed record DescribeAnomalyDetectorRequest
{
    /// <summary>
    /// The identifier of the workspace containing the anomaly detector.
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// The identifier of the anomaly detector to describe.
    /// </summary>
    public required string AnomalyDetectorId { get; init; }
}
