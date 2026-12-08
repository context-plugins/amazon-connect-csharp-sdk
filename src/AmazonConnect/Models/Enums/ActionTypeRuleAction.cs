using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of action that creates a rule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionTypeRuleAction>))]
public sealed class ActionTypeRuleAction : OpenStringEnum<ActionTypeRuleAction>
{
    private ActionTypeRuleAction(string value) : base(value)
    {
    }

    public static readonly ActionTypeRuleAction CreateTask = new("CREATE_TASK");

    public static readonly ActionTypeRuleAction AssignContactCategory = new("ASSIGN_CONTACT_CATEGORY");

    public static readonly ActionTypeRuleAction GenerateEventbridgeEvent = new("GENERATE_EVENTBRIDGE_EVENT");

    public static readonly ActionTypeRuleAction SendNotification = new("SEND_NOTIFICATION");

    public static readonly ActionTypeRuleAction CreateCase = new("CREATE_CASE");

    public static readonly ActionTypeRuleAction UpdateCase = new("UPDATE_CASE");

    public static readonly ActionTypeRuleAction AssignSla = new("ASSIGN_SLA");

    public static readonly ActionTypeRuleAction EndAssociatedTasks = new("END_ASSOCIATED_TASKS");

    public static readonly ActionTypeRuleAction EndAssociatedEmails = new("END_ASSOCIATED_EMAILS");

    public static readonly ActionTypeRuleAction SubmitAutoEvaluation = new("SUBMIT_AUTO_EVALUATION");

    public static readonly ActionTypeRuleAction ExtractInformation = new("EXTRACT_INFORMATION");

    public static readonly ActionTypeRuleAction SendInAppNotification = new("SEND_IN_APP_NOTIFICATION");

    public TResult Match<TResult>(Func<TResult> onCreateTask,
        Func<TResult> onAssignContactCategory,
        Func<TResult> onGenerateEventbridgeEvent,
        Func<TResult> onSendNotification,
        Func<TResult> onCreateCase,
        Func<TResult> onUpdateCase,
        Func<TResult> onAssignSla,
        Func<TResult> onEndAssociatedTasks,
        Func<TResult> onEndAssociatedEmails,
        Func<TResult> onSubmitAutoEvaluation,
        Func<TResult> onExtractInformation,
        Func<TResult> onSendInAppNotification,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateTask => onCreateTask(),
            _ when this == AssignContactCategory => onAssignContactCategory(),
            _ when this == GenerateEventbridgeEvent => onGenerateEventbridgeEvent(),
            _ when this == SendNotification => onSendNotification(),
            _ when this == CreateCase => onCreateCase(),
            _ when this == UpdateCase => onUpdateCase(),
            _ when this == AssignSla => onAssignSla(),
            _ when this == EndAssociatedTasks => onEndAssociatedTasks(),
            _ when this == EndAssociatedEmails => onEndAssociatedEmails(),
            _ when this == SubmitAutoEvaluation => onSubmitAutoEvaluation(),
            _ when this == ExtractInformation => onExtractInformation(),
            _ when this == SendInAppNotification => onSendInAppNotification(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateTask,
        Action onAssignContactCategory,
        Action onGenerateEventbridgeEvent,
        Action onSendNotification,
        Action onCreateCase,
        Action onUpdateCase,
        Action onAssignSla,
        Action onEndAssociatedTasks,
        Action onEndAssociatedEmails,
        Action onSubmitAutoEvaluation,
        Action onExtractInformation,
        Action onSendInAppNotification,
        Action<string> otherwise)
    {
        if (this == CreateTask) onCreateTask();
        else if (this == AssignContactCategory) onAssignContactCategory();
        else if (this == GenerateEventbridgeEvent) onGenerateEventbridgeEvent();
        else if (this == SendNotification) onSendNotification();
        else if (this == CreateCase) onCreateCase();
        else if (this == UpdateCase) onUpdateCase();
        else if (this == AssignSla) onAssignSla();
        else if (this == EndAssociatedTasks) onEndAssociatedTasks();
        else if (this == EndAssociatedEmails) onEndAssociatedEmails();
        else if (this == SubmitAutoEvaluation) onSubmitAutoEvaluation();
        else if (this == ExtractInformation) onExtractInformation();
        else if (this == SendInAppNotification) onSendInAppNotification();
        else otherwise(Value);
    }
}
