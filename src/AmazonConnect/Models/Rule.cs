using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record Rule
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

    [JsonPropertyName("TriggerEventSource")]
    public required RuleTriggerEventSource TriggerEventSource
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
    /// The conditions of the rule.
    /// </summary>
    [JsonPropertyName("Function")]
    public required string Function
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of actions to be run when the rule is triggered.
    /// </summary>
    [JsonPropertyName("Actions")]
    public required IReadOnlyList<RuleAction> Actions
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreEvaluationFilters")]
    public PreEvaluationFilters? PreEvaluationFilters { get; init; }

    /// <summary>
    /// The timestamp for when the rule was created.
    /// </summary>
    [JsonPropertyName("CreatedTime")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// The timestamp for the when the rule was last updated.
    /// </summary>
    [JsonPropertyName("LastUpdatedTime")]
    public required DateTimeOffset LastUpdatedTime { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who last updated the rule.
    /// </summary>
    [JsonPropertyName("LastUpdatedBy")]
    public required string LastUpdatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource. For example, { "Tags": {"key1":"value1", "key2":"value2"} }.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Rule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && RuleId.ValueEquals(other.RuleId)
            && RuleArn.ValueEquals(other.RuleArn)
            && TriggerEventSource.ValueEquals(other.TriggerEventSource)
            && RuleCapabilityTiers.ValueEquals(other.RuleCapabilityTiers)
            && Function.ValueEquals(other.Function)
            && Actions.ValueEquals(other.Actions)
            && PublishStatus.ValueEquals(other.PublishStatus)
            && PreEvaluationFilters.ValueEquals(other.PreEvaluationFilters)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && LastUpdatedBy.ValueEquals(other.LastUpdatedBy)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(RuleId);
        hash.AddValue(RuleArn);
        hash.AddValue(TriggerEventSource);
        hash.AddValue(RuleCapabilityTiers);
        hash.AddValue(Function);
        hash.AddValue(Actions);
        hash.AddValue(PublishStatus);
        hash.AddValue(PreEvaluationFilters);
        hash.AddValue(CreatedTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(LastUpdatedBy);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
