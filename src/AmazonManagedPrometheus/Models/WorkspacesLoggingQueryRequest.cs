using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Extensions;
using AmazonManagedPrometheus.Core.Models;

namespace AmazonManagedPrometheus.Models;

public record WorkspacesLoggingQueryRequest
{
    /// <summary>
    /// The destinations where query logs will be sent. Only CloudWatch Logs destination is supported. The list must contain exactly one element.
    /// </summary>
    [JsonPropertyName("destinations")]
    public required IReadOnlyList<LoggingDestination> Destinations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// (Optional) A unique, case-sensitive identifier that you can provide to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WorkspacesLoggingQueryRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Destinations.ValueEquals(other.Destinations)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Destinations);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
