using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RuleAction
{
    /// <summary>
    /// The type of action that creates a rule.
    /// </summary>
    [JsonPropertyName("ActionType")]
    public required ActionTypeRuleAction ActionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskAction")]
    public TaskActionDefinition? TaskAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventBridgeAction")]
    public EventBridgeActionDefinition? EventBridgeAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssignContactCategoryAction")]
    public IReadOnlyDictionary<string, JsonElement>? AssignContactCategoryAction
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendNotificationAction")]
    public SendNotificationActionDefinition? SendNotificationAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateCaseAction")]
    public CreateCaseActionDefinition? CreateCaseAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateCaseAction")]
    public UpdateCaseActionDefinition? UpdateCaseAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssignSlaAction")]
    public AssignSlaActionDefinition? AssignSlaAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndAssociatedTasksAction")]
    public IReadOnlyDictionary<string, JsonElement>? EndAssociatedTasksAction
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndAssociatedEmailsAction")]
    public IReadOnlyDictionary<string, JsonElement>? EndAssociatedEmailsAction
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubmitAutoEvaluationAction")]
    public SubmitAutoEvaluationActionDefinition? SubmitAutoEvaluationAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtractInformationAction")]
    public ExtractInformationActionDefinition? ExtractInformationAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendInAppNotificationAction")]
    public SendInAppNotificationActionDefinition? SendInAppNotificationAction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RuleAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionType.ValueEquals(other.ActionType)
            && TaskAction.ValueEquals(other.TaskAction)
            && EventBridgeAction.ValueEquals(other.EventBridgeAction)
            && AssignContactCategoryAction.ValueEquals(other.AssignContactCategoryAction)
            && SendNotificationAction.ValueEquals(other.SendNotificationAction)
            && CreateCaseAction.ValueEquals(other.CreateCaseAction)
            && UpdateCaseAction.ValueEquals(other.UpdateCaseAction)
            && AssignSlaAction.ValueEquals(other.AssignSlaAction)
            && EndAssociatedTasksAction.ValueEquals(other.EndAssociatedTasksAction)
            && EndAssociatedEmailsAction.ValueEquals(other.EndAssociatedEmailsAction)
            && SubmitAutoEvaluationAction.ValueEquals(other.SubmitAutoEvaluationAction)
            && ExtractInformationAction.ValueEquals(other.ExtractInformationAction)
            && SendInAppNotificationAction.ValueEquals(other.SendInAppNotificationAction)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActionType);
        hash.AddValue(TaskAction);
        hash.AddValue(EventBridgeAction);
        hash.AddValue(AssignContactCategoryAction);
        hash.AddValue(SendNotificationAction);
        hash.AddValue(CreateCaseAction);
        hash.AddValue(UpdateCaseAction);
        hash.AddValue(AssignSlaAction);
        hash.AddValue(EndAssociatedTasksAction);
        hash.AddValue(EndAssociatedEmailsAction);
        hash.AddValue(SubmitAutoEvaluationAction);
        hash.AddValue(ExtractInformationAction);
        hash.AddValue(SendInAppNotificationAction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
