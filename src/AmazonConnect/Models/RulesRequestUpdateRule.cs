using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RulesRequestUpdateRule
{
    /// <summary>
    /// The name of the rule. You can change the name only if TriggerEventSource is one of the following values: OnZendeskTicketCreate | OnZendeskTicketStatusUpdate | OnSalesforceCaseCreate
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RulesRequestUpdateRule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Function.ValueEquals(other.Function)
            && Actions.ValueEquals(other.Actions)
            && PublishStatus.ValueEquals(other.PublishStatus)
            && PreEvaluationFilters.ValueEquals(other.PreEvaluationFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Function);
        hash.AddValue(Actions);
        hash.AddValue(PublishStatus);
        hash.AddValue(PreEvaluationFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
