using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record RuleBasedMatchingRequest
{
    /// <summary>
    /// The flag that enables the rule-based matching process of duplicate profiles.
    /// </summary>
    [JsonPropertyName("Enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    /// Configures how the rule-based matching process should match profiles. You can have up to 15 MatchingRule in the MatchingRules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchingRules")]
    public IReadOnlyList<MatchingRule>? MatchingRules { get; init; }

    /// <summary>
    /// MatchingRule
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxAllowedRuleLevelForMerging")]
    public int? MaxAllowedRuleLevelForMerging { get; init; }

    /// <summary>
    /// Indicates the maximum allowed rule level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxAllowedRuleLevelForMatching")]
    public int? MaxAllowedRuleLevelForMatching { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeTypesSelector")]
    public AttributeTypesSelector? AttributeTypesSelector { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConflictResolution")]
    public ConflictResolution? ConflictResolution { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportingConfig")]
    public ExportingConfig? ExportingConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RuleBasedMatchingRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Enabled.ValueEquals(other.Enabled)
            && MatchingRules.ValueEquals(other.MatchingRules)
            && MaxAllowedRuleLevelForMerging.ValueEquals(other.MaxAllowedRuleLevelForMerging)
            && MaxAllowedRuleLevelForMatching.ValueEquals(other.MaxAllowedRuleLevelForMatching)
            && AttributeTypesSelector.ValueEquals(other.AttributeTypesSelector)
            && ConflictResolution.ValueEquals(other.ConflictResolution)
            && ExportingConfig.ValueEquals(other.ExportingConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Enabled);
        hash.AddValue(MatchingRules);
        hash.AddValue(MaxAllowedRuleLevelForMerging);
        hash.AddValue(MaxAllowedRuleLevelForMatching);
        hash.AddValue(AttributeTypesSelector);
        hash.AddValue(ConflictResolution);
        hash.AddValue(ExportingConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
