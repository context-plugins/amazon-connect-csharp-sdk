using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RequiredCaseRule
{
    /// <summary>
    /// The value of the rule (that is, whether the field is required) should none of the conditions evaluate to true.
    /// </summary>
    [JsonPropertyName("defaultValue")]
    public required bool DefaultValue { get; init; }

    /// <summary>
    /// List of conditions for the required rule; the first condition to evaluate to true dictates the value of the rule.
    /// </summary>
    [JsonPropertyName("conditions")]
    public required IReadOnlyList<CasesBooleanCondition> Conditions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RequiredCaseRule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DefaultValue.ValueEquals(other.DefaultValue)
            && Conditions.ValueEquals(other.Conditions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DefaultValue);
        hash.AddValue(Conditions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
