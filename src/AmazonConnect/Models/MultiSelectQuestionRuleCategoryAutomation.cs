using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record MultiSelectQuestionRuleCategoryAutomation
{
    /// <summary>
    /// The category name for this automation rule.
    /// </summary>
    [JsonPropertyName("Category")]
    public required string Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The condition for this automation rule.
    /// </summary>
    [JsonPropertyName("Condition")]
    public required ConditionMultiSelectQuestionRuleCategoryAutomation Condition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Reference IDs of options for this automation rule.
    /// </summary>
    [JsonPropertyName("OptionRefIds")]
    public required IReadOnlyList<string> OptionRefIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MultiSelectQuestionRuleCategoryAutomation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Category.ValueEquals(other.Category)
            && Condition.ValueEquals(other.Condition)
            && OptionRefIds.ValueEquals(other.OptionRefIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Category);
        hash.AddValue(Condition);
        hash.AddValue(OptionRefIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
