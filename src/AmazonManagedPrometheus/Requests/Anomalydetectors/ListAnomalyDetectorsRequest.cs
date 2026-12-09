namespace AmazonManagedPrometheus.Requests.Anomalydetectors;

/// <summary>
/// The inputs of the ListAnomalyDetectors operation.
/// </summary>
public sealed record ListAnomalyDetectorsRequest
{
    /// <summary>
    /// The identifier of the workspace containing the anomaly detectors to list.
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// Filters the results to anomaly detectors with the specified alias.
    /// </summary>
    public string? Alias { get; init; }

    /// <summary>
    /// The maximum number of results to return in a single call. Valid range is 1 to 1000.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token to continue retrieving results.
    /// </summary>
    public string? NextToken { get; init; }
}
