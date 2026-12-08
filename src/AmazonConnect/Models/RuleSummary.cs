using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RuleSummary
{
    /// <summary>
    /// The name of the rule.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for the rule.
    /// </summary>
    [JsonPropertyName("RuleId")]
    public required string RuleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the rule.
    /// </summary>
    [JsonPropertyName("RuleArn")]
    public required string RuleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the event source.
    /// </summary>
    [JsonPropertyName("EventSourceName")]
    public required EventSourceName EventSourceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The publish status of the rule.
    /// </summary>
    [JsonPropertyName("PublishStatus")]
    public required PublishStatus PublishStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of capability tiers associated with the rule. Used for categorizing rules by capability (for example, GenerativeAI).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleCapabilityTiers")]
    public IReadOnlyList<RuleCapabilityTier>? RuleCapabilityTiers { get; init; }

    /// <summary>
    /// A list of ActionTypes associated with a rule.
    /// </summary>
    [JsonPropertyName("ActionSummaries")]
    public required IReadOnlyList<ActionSummary> ActionSummaries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp for when the rule was created.
    /// </summary>
    [JsonPropertyName("CreatedTime")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// The timestamp for when the rule was last updated.
    /// </summary>
    [JsonPropertyName("LastUpdatedTime")]
    public required DateTimeOffset LastUpdatedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RuleSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && RuleId.ValueEquals(other.RuleId)
            && RuleArn.ValueEquals(other.RuleArn)
            && EventSourceName.ValueEquals(other.EventSourceName)
            && PublishStatus.ValueEquals(other.PublishStatus)
            && RuleCapabilityTiers.ValueEquals(other.RuleCapabilityTiers)
            && ActionSummaries.ValueEquals(other.ActionSummaries)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(RuleId);
        hash.AddValue(RuleArn);
        hash.AddValue(EventSourceName);
        hash.AddValue(PublishStatus);
        hash.AddValue(RuleCapabilityTiers);
        hash.AddValue(ActionSummaries);
        hash.AddValue(CreatedTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
