using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationFormItemEnablementCondition
{
    /// <summary>
    /// Operands of the enablement condition.
    /// </summary>
    [JsonPropertyName("Operands")]
    public required IReadOnlyList<EvaluationFormItemEnablementConditionOperand> Operands
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The operator to be used to be applied to operands if more than one provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public OperatorAmazonConnectServiceContactEvaluationsApi? Operator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationFormItemEnablementCondition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Operands.ValueEquals(other.Operands)
            && Operator.ValueEquals(other.Operator)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Operands);
        hash.AddValue(Operator);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
