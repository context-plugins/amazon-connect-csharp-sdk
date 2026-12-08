using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record DataTableEvaluatedValue
{
    /// <summary>
    /// The value's record ID.
    /// </summary>
    [JsonPropertyName("RecordId")]
    public required string RecordId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value's primary values.
    /// </summary>
    [JsonPropertyName("PrimaryValues")]
    public required IReadOnlyList<PrimaryValue> PrimaryValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value's attribute name.
    /// </summary>
    [JsonPropertyName("AttributeName")]
    public required string AttributeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value's value type.
    /// </summary>
    [JsonPropertyName("ValueType")]
    public required ValueTypeAmazonConnectServiceValuesApi ValueType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value's found.
    /// </summary>
    [JsonPropertyName("Found")]
    public required bool Found { get; init; }

    /// <summary>
    /// The value's error.
    /// </summary>
    [JsonPropertyName("Error")]
    public required bool Error { get; init; }

    /// <summary>
    /// The value's evaluated value.
    /// </summary>
    [JsonPropertyName("EvaluatedValue")]
    public required string EvaluatedValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataTableEvaluatedValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecordId.ValueEquals(other.RecordId)
            && PrimaryValues.ValueEquals(other.PrimaryValues)
            && AttributeName.ValueEquals(other.AttributeName)
            && ValueType.ValueEquals(other.ValueType)
            && Found.ValueEquals(other.Found)
            && Error.ValueEquals(other.Error)
            && EvaluatedValue.ValueEquals(other.EvaluatedValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecordId);
        hash.AddValue(PrimaryValues);
        hash.AddValue(AttributeName);
        hash.AddValue(ValueType);
        hash.AddValue(Found);
        hash.AddValue(Error);
        hash.AddValue(EvaluatedValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
