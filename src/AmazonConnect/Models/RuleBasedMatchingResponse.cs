using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RuleBasedMatchingResponse
{
    /// <summary>
    /// The flag that enables the rule-based matching process of duplicate profiles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// Configures how the rule-based matching process should match profiles. You can have up to 15 MatchingRule in the MatchingRules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchingRules")]
    public IReadOnlyList<MatchingRule>? MatchingRules { get; init; }

    /// <summary>
    /// PENDING The first status after configuration a rule-based matching rule. If it is an existing domain, the rule-based Identity Resolution waits one hour before creating the matching rule. If it is a new domain, the system will skip the PENDING stage. IN_PROGRESS The system is creating the rule-based matching rule. Under this status, the system is evaluating the existing data and you can no longer change the Rule-based matching configuration. ACTIVE The rule is ready to use. You can change the rule a day after the status is in ACTIVE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonConnectServiceDomainApi? Status { get; init; }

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

    public virtual bool Equals(RuleBasedMatchingResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Enabled.ValueEquals(other.Enabled)
            && MatchingRules.ValueEquals(other.MatchingRules)
            && Status.ValueEquals(other.Status)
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
        hash.AddValue(Status);
        hash.AddValue(MaxAllowedRuleLevelForMerging);
        hash.AddValue(MaxAllowedRuleLevelForMatching);
        hash.AddValue(AttributeTypesSelector);
        hash.AddValue(ConflictResolution);
        hash.AddValue(ExportingConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
