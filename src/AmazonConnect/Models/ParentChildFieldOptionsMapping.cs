using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ParentChildFieldOptionsMapping
{
    /// <summary>
    /// The value in the parent field.
    /// </summary>
    [JsonPropertyName("parentFieldOptionValue")]
    public required string ParentFieldOptionValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of allowed values in the child field.
    /// </summary>
    [JsonPropertyName("childFieldOptionValues")]
    public required IReadOnlyList<string> ChildFieldOptionValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ParentChildFieldOptionsMapping? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ParentFieldOptionValue.ValueEquals(other.ParentFieldOptionValue)
            && ChildFieldOptionValues.ValueEquals(other.ChildFieldOptionValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ParentFieldOptionValue);
        hash.AddValue(ChildFieldOptionValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
