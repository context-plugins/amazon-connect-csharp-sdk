using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DataTablesValuesEvaluateRequest
{
    /// <summary>
    /// A list of value evaluation sets specifying which primary values and attributes to evaluate.
    /// </summary>
    [JsonPropertyName("Values")]
    public required IReadOnlyList<DataTableValueEvaluationSet> Values
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional IANA timezone identifier to use when resolving time based dynamic values. Defaults to the data table time zone if not provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeZone")]
    public string? TimeZone { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataTablesValuesEvaluateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Values.ValueEquals(other.Values)
            && TimeZone.ValueEquals(other.TimeZone)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Values);
        hash.AddValue(TimeZone);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
