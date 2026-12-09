using System.Collections.Generic;

namespace AmazonManagedPrometheus.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The ARN of the resource from which to remove a tag.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The keys of the tags to remove.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
