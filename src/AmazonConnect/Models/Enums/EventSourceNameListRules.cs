using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EventSourceNameListRules>))]
public sealed class EventSourceNameListRules : OpenStringEnum<EventSourceNameListRules>
{
    private EventSourceNameListRules(string value) : base(value)
    {
    }

    public static readonly EventSourceNameListRules OnPostCallAnalysisAvailable = new("OnPostCallAnalysisAvailable");

    public static readonly EventSourceNameListRules OnRealTimeCallAnalysisAvailable = new(
        "OnRealTimeCallAnalysisAvailable");

    public static readonly EventSourceNameListRules OnRealTimeChatAnalysisAvailable = new(
        "OnRealTimeChatAnalysisAvailable");

    public static readonly EventSourceNameListRules OnPostChatAnalysisAvailable = new("OnPostChatAnalysisAvailable");

    public static readonly EventSourceNameListRules OnAfterCallWorkAvailable = new("OnAfterCallWorkAvailable");

    public static readonly EventSourceNameListRules OnAfterChatWorkAvailable = new("OnAfterChatWorkAvailable");

    public static readonly EventSourceNameListRules OnEmailAnalysisAvailable = new("OnEmailAnalysisAvailable");

    public static readonly EventSourceNameListRules OnZendeskTicketCreate = new("OnZendeskTicketCreate");

    public static readonly EventSourceNameListRules OnZendeskTicketStatusUpdate = new("OnZendeskTicketStatusUpdate");

    public static readonly EventSourceNameListRules OnSalesforceCaseCreate = new("OnSalesforceCaseCreate");

    public static readonly EventSourceNameListRules OnContactEvaluationSubmit = new("OnContactEvaluationSubmit");

    public static readonly EventSourceNameListRules OnMetricDataUpdate = new("OnMetricDataUpdate");

    public static readonly EventSourceNameListRules OnCaseCreate = new("OnCaseCreate");

    public static readonly EventSourceNameListRules OnCaseUpdate = new("OnCaseUpdate");

    public static readonly EventSourceNameListRules OnSlaBreach = new("OnSlaBreach");

    public static readonly EventSourceNameListRules OnAlertUpdate = new("OnAlertUpdate");

    public static readonly EventSourceNameListRules OnSchedulePublish = new("OnSchedulePublish");

    public static readonly EventSourceNameListRules OnScheduleUpdate = new("OnScheduleUpdate");

    public static readonly EventSourceNameListRules OnScheduleTimeOffRequestActivity = new(
        "OnScheduleTimeOffRequestActivity");

    public TResult Match<TResult>(Func<TResult> onOnPostCallAnalysisAvailable,
        Func<TResult> onOnRealTimeCallAnalysisAvailable,
        Func<TResult> onOnRealTimeChatAnalysisAvailable,
        Func<TResult> onOnPostChatAnalysisAvailable,
        Func<TResult> onOnAfterCallWorkAvailable,
        Func<TResult> onOnAfterChatWorkAvailable,
        Func<TResult> onOnEmailAnalysisAvailable,
        Func<TResult> onOnZendeskTicketCreate,
        Func<TResult> onOnZendeskTicketStatusUpdate,
        Func<TResult> onOnSalesforceCaseCreate,
        Func<TResult> onOnContactEvaluationSubmit,
        Func<TResult> onOnMetricDataUpdate,
        Func<TResult> onOnCaseCreate,
        Func<TResult> onOnCaseUpdate,
        Func<TResult> onOnSlaBreach,
        Func<TResult> onOnAlertUpdate,
        Func<TResult> onOnSchedulePublish,
        Func<TResult> onOnScheduleUpdate,
        Func<TResult> onOnScheduleTimeOffRequestActivity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnPostCallAnalysisAvailable => onOnPostCallAnalysisAvailable(),
            _ when this == OnRealTimeCallAnalysisAvailable => onOnRealTimeCallAnalysisAvailable(),
            _ when this == OnRealTimeChatAnalysisAvailable => onOnRealTimeChatAnalysisAvailable(),
            _ when this == OnPostChatAnalysisAvailable => onOnPostChatAnalysisAvailable(),
            _ when this == OnAfterCallWorkAvailable => onOnAfterCallWorkAvailable(),
            _ when this == OnAfterChatWorkAvailable => onOnAfterChatWorkAvailable(),
            _ when this == OnEmailAnalysisAvailable => onOnEmailAnalysisAvailable(),
            _ when this == OnZendeskTicketCreate => onOnZendeskTicketCreate(),
            _ when this == OnZendeskTicketStatusUpdate => onOnZendeskTicketStatusUpdate(),
            _ when this == OnSalesforceCaseCreate => onOnSalesforceCaseCreate(),
            _ when this == OnContactEvaluationSubmit => onOnContactEvaluationSubmit(),
            _ when this == OnMetricDataUpdate => onOnMetricDataUpdate(),
            _ when this == OnCaseCreate => onOnCaseCreate(),
            _ when this == OnCaseUpdate => onOnCaseUpdate(),
            _ when this == OnSlaBreach => onOnSlaBreach(),
            _ when this == OnAlertUpdate => onOnAlertUpdate(),
            _ when this == OnSchedulePublish => onOnSchedulePublish(),
            _ when this == OnScheduleUpdate => onOnScheduleUpdate(),
            _ when this == OnScheduleTimeOffRequestActivity => onOnScheduleTimeOffRequestActivity(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnPostCallAnalysisAvailable,
        Action onOnRealTimeCallAnalysisAvailable,
        Action onOnRealTimeChatAnalysisAvailable,
        Action onOnPostChatAnalysisAvailable,
        Action onOnAfterCallWorkAvailable,
        Action onOnAfterChatWorkAvailable,
        Action onOnEmailAnalysisAvailable,
        Action onOnZendeskTicketCreate,
        Action onOnZendeskTicketStatusUpdate,
        Action onOnSalesforceCaseCreate,
        Action onOnContactEvaluationSubmit,
        Action onOnMetricDataUpdate,
        Action onOnCaseCreate,
        Action onOnCaseUpdate,
        Action onOnSlaBreach,
        Action onOnAlertUpdate,
        Action onOnSchedulePublish,
        Action onOnScheduleUpdate,
        Action onOnScheduleTimeOffRequestActivity,
        Action<string> otherwise)
    {
        if (this == OnPostCallAnalysisAvailable) onOnPostCallAnalysisAvailable();
        else if (this == OnRealTimeCallAnalysisAvailable) onOnRealTimeCallAnalysisAvailable();
        else if (this == OnRealTimeChatAnalysisAvailable) onOnRealTimeChatAnalysisAvailable();
        else if (this == OnPostChatAnalysisAvailable) onOnPostChatAnalysisAvailable();
        else if (this == OnAfterCallWorkAvailable) onOnAfterCallWorkAvailable();
        else if (this == OnAfterChatWorkAvailable) onOnAfterChatWorkAvailable();
        else if (this == OnEmailAnalysisAvailable) onOnEmailAnalysisAvailable();
        else if (this == OnZendeskTicketCreate) onOnZendeskTicketCreate();
        else if (this == OnZendeskTicketStatusUpdate) onOnZendeskTicketStatusUpdate();
        else if (this == OnSalesforceCaseCreate) onOnSalesforceCaseCreate();
        else if (this == OnContactEvaluationSubmit) onOnContactEvaluationSubmit();
        else if (this == OnMetricDataUpdate) onOnMetricDataUpdate();
        else if (this == OnCaseCreate) onOnCaseCreate();
        else if (this == OnCaseUpdate) onOnCaseUpdate();
        else if (this == OnSlaBreach) onOnSlaBreach();
        else if (this == OnAlertUpdate) onOnAlertUpdate();
        else if (this == OnSchedulePublish) onOnSchedulePublish();
        else if (this == OnScheduleUpdate) onOnScheduleUpdate();
        else if (this == OnScheduleTimeOffRequestActivity) onOnScheduleTimeOffRequestActivity();
        else otherwise(Value);
    }
}
