using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The name of the event source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventSourceName>))]
public sealed class EventSourceName : OpenStringEnum<EventSourceName>
{
    private EventSourceName(string value) : base(value)
    {
    }

    public static readonly EventSourceName OnPostCallAnalysisAvailable = new("OnPostCallAnalysisAvailable");

    public static readonly EventSourceName OnRealTimeCallAnalysisAvailable = new("OnRealTimeCallAnalysisAvailable");

    public static readonly EventSourceName OnRealTimeChatAnalysisAvailable = new("OnRealTimeChatAnalysisAvailable");

    public static readonly EventSourceName OnPostChatAnalysisAvailable = new("OnPostChatAnalysisAvailable");

    public static readonly EventSourceName OnAfterCallWorkAvailable = new("OnAfterCallWorkAvailable");

    public static readonly EventSourceName OnAfterChatWorkAvailable = new("OnAfterChatWorkAvailable");

    public static readonly EventSourceName OnEmailAnalysisAvailable = new("OnEmailAnalysisAvailable");

    public static readonly EventSourceName OnZendeskTicketCreate = new("OnZendeskTicketCreate");

    public static readonly EventSourceName OnZendeskTicketStatusUpdate = new("OnZendeskTicketStatusUpdate");

    public static readonly EventSourceName OnSalesforceCaseCreate = new("OnSalesforceCaseCreate");

    public static readonly EventSourceName OnContactEvaluationSubmit = new("OnContactEvaluationSubmit");

    public static readonly EventSourceName OnMetricDataUpdate = new("OnMetricDataUpdate");

    public static readonly EventSourceName OnCaseCreate = new("OnCaseCreate");

    public static readonly EventSourceName OnCaseUpdate = new("OnCaseUpdate");

    public static readonly EventSourceName OnSlaBreach = new("OnSlaBreach");

    public static readonly EventSourceName OnAlertUpdate = new("OnAlertUpdate");

    public static readonly EventSourceName OnSchedulePublish = new("OnSchedulePublish");

    public static readonly EventSourceName OnScheduleUpdate = new("OnScheduleUpdate");

    public static readonly EventSourceName OnScheduleTimeOffRequestActivity = new("OnScheduleTimeOffRequestActivity");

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
