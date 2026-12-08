using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AttributeDetails
{
    /// <summary>
    /// A list of attribute items specified in the mathematical expression.
    /// </summary>
    [JsonPropertyName("Attributes")]
    public required IReadOnlyList<AttributeItem> Attributes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Mathematical expression that is performed on attribute items provided in the attribute list. Each element in the expression should follow the structure of \"{ObjectTypeName.AttributeName}\".
    /// </summary>
    [JsonPropertyName("Expression")]
    public required string Expression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributeDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Attributes.ValueEquals(other.Attributes)
            && Expression.ValueEquals(other.Expression)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Attributes);
        hash.AddValue(Expression);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
