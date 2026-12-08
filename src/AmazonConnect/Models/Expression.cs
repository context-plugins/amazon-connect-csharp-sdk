using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record Expression
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeCondition")]
    public AttributeCondition? AttributeCondition { get; init; }

    /// <summary>
    /// List of routing expressions which will be AND-ed together.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AndExpression")]
    public IReadOnlyList<Expression>? AndExpression { get; init; }

    /// <summary>
    /// List of routing expressions which will be OR-ed together.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrExpression")]
    public IReadOnlyList<Expression>? OrExpression { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotAttributeCondition")]
    public AttributeCondition? NotAttributeCondition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Expression? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttributeCondition.ValueEquals(other.AttributeCondition)
            && AndExpression.ValueEquals(other.AndExpression)
            && OrExpression.ValueEquals(other.OrExpression)
            && NotAttributeCondition.ValueEquals(other.NotAttributeCondition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttributeCondition);
        hash.AddValue(AndExpression);
        hash.AddValue(OrExpression);
        hash.AddValue(NotAttributeCondition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
