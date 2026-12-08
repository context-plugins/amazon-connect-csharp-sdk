using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationFormItemEnablementExpression
{
    [JsonPropertyName("Source")]
    public required EvaluationFormItemEnablementSource Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of values from source item.
    /// </summary>
    [JsonPropertyName("Values")]
    public required IReadOnlyList<EvaluationFormItemEnablementSourceValue> Values
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A comparator to be used against list of values.
    /// </summary>
    [JsonPropertyName("Comparator")]
    public required Comparator Comparator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationFormItemEnablementExpression? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Source.ValueEquals(other.Source)
            && Values.ValueEquals(other.Values)
            && Comparator.ValueEquals(other.Comparator)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Source);
        hash.AddValue(Values);
        hash.AddValue(Comparator);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
