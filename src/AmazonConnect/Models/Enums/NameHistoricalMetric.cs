using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The name of the metric. Following is a list of each supported metric mapped to the UI name, linked to a detailed description in the Connect Customer Administrator Guide. ABANDON_TIME Unit: SECONDS Statistic: AVG UI name: Average queue abandon time AFTER_CONTACT_WORK_TIME Unit: SECONDS Statistic: AVG UI name: After contact work time API_CONTACTS_HANDLED Unit: COUNT Statistic: SUM UI name: API contacts handled AVG_HOLD_TIME Unit: SECONDS Statistic: AVG UI name: Average customer hold time CALLBACK_CONTACTS_HANDLED Unit: COUNT Statistic: SUM UI name: Callback contacts handled CONTACTS_ABANDONED Un
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameHistoricalMetric>))]
public sealed class NameHistoricalMetric : OpenStringEnum<NameHistoricalMetric>
{
    private NameHistoricalMetric(string value) : base(value)
    {
    }

    public static readonly NameHistoricalMetric ContactsQueued = new("CONTACTS_QUEUED");

    public static readonly NameHistoricalMetric ContactsHandled = new("CONTACTS_HANDLED");

    public static readonly NameHistoricalMetric ContactsAbandoned = new("CONTACTS_ABANDONED");

    public static readonly NameHistoricalMetric ContactsConsulted = new("CONTACTS_CONSULTED");

    public static readonly NameHistoricalMetric ContactsAgentHungUpFirst = new("CONTACTS_AGENT_HUNG_UP_FIRST");

    public static readonly NameHistoricalMetric ContactsHandledIncoming = new("CONTACTS_HANDLED_INCOMING");

    public static readonly NameHistoricalMetric ContactsHandledOutbound = new("CONTACTS_HANDLED_OUTBOUND");

    public static readonly NameHistoricalMetric ContactsHoldAbandons = new("CONTACTS_HOLD_ABANDONS");

    public static readonly NameHistoricalMetric ContactsTransferredIn = new("CONTACTS_TRANSFERRED_IN");

    public static readonly NameHistoricalMetric ContactsTransferredOut = new("CONTACTS_TRANSFERRED_OUT");

    public static readonly NameHistoricalMetric ContactsTransferredInFromQueue = new(
        "CONTACTS_TRANSFERRED_IN_FROM_QUEUE");

    public static readonly NameHistoricalMetric ContactsTransferredOutFromQueue = new(
        "CONTACTS_TRANSFERRED_OUT_FROM_QUEUE");

    public static readonly NameHistoricalMetric ContactsMissed = new("CONTACTS_MISSED");

    public static readonly NameHistoricalMetric CallbackContactsHandled = new("CALLBACK_CONTACTS_HANDLED");

    public static readonly NameHistoricalMetric ApiContactsHandled = new("API_CONTACTS_HANDLED");

    public static readonly NameHistoricalMetric Occupancy = new("OCCUPANCY");

    public static readonly NameHistoricalMetric HandleTime = new("HANDLE_TIME");

    public static readonly NameHistoricalMetric AfterContactWorkTime = new("AFTER_CONTACT_WORK_TIME");

    public static readonly NameHistoricalMetric QueuedTime = new("QUEUED_TIME");

    public static readonly NameHistoricalMetric AbandonTime = new("ABANDON_TIME");

    public static readonly NameHistoricalMetric QueueAnswerTime = new("QUEUE_ANSWER_TIME");

    public static readonly NameHistoricalMetric HoldTime = new("HOLD_TIME");

    public static readonly NameHistoricalMetric InteractionTime = new("INTERACTION_TIME");

    public static readonly NameHistoricalMetric InteractionAndHoldTime = new("INTERACTION_AND_HOLD_TIME");

    public static readonly NameHistoricalMetric ServiceLevel = new("SERVICE_LEVEL");

    public TResult Match<TResult>(Func<TResult> onContactsQueued,
        Func<TResult> onContactsHandled,
        Func<TResult> onContactsAbandoned,
        Func<TResult> onContactsConsulted,
        Func<TResult> onContactsAgentHungUpFirst,
        Func<TResult> onContactsHandledIncoming,
        Func<TResult> onContactsHandledOutbound,
        Func<TResult> onContactsHoldAbandons,
        Func<TResult> onContactsTransferredIn,
        Func<TResult> onContactsTransferredOut,
        Func<TResult> onContactsTransferredInFromQueue,
        Func<TResult> onContactsTransferredOutFromQueue,
        Func<TResult> onContactsMissed,
        Func<TResult> onCallbackContactsHandled,
        Func<TResult> onApiContactsHandled,
        Func<TResult> onOccupancy,
        Func<TResult> onHandleTime,
        Func<TResult> onAfterContactWorkTime,
        Func<TResult> onQueuedTime,
        Func<TResult> onAbandonTime,
        Func<TResult> onQueueAnswerTime,
        Func<TResult> onHoldTime,
        Func<TResult> onInteractionTime,
        Func<TResult> onInteractionAndHoldTime,
        Func<TResult> onServiceLevel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContactsQueued => onContactsQueued(),
            _ when this == ContactsHandled => onContactsHandled(),
            _ when this == ContactsAbandoned => onContactsAbandoned(),
            _ when this == ContactsConsulted => onContactsConsulted(),
            _ when this == ContactsAgentHungUpFirst => onContactsAgentHungUpFirst(),
            _ when this == ContactsHandledIncoming => onContactsHandledIncoming(),
            _ when this == ContactsHandledOutbound => onContactsHandledOutbound(),
            _ when this == ContactsHoldAbandons => onContactsHoldAbandons(),
            _ when this == ContactsTransferredIn => onContactsTransferredIn(),
            _ when this == ContactsTransferredOut => onContactsTransferredOut(),
            _ when this == ContactsTransferredInFromQueue => onContactsTransferredInFromQueue(),
            _ when this == ContactsTransferredOutFromQueue => onContactsTransferredOutFromQueue(),
            _ when this == ContactsMissed => onContactsMissed(),
            _ when this == CallbackContactsHandled => onCallbackContactsHandled(),
            _ when this == ApiContactsHandled => onApiContactsHandled(),
            _ when this == Occupancy => onOccupancy(),
            _ when this == HandleTime => onHandleTime(),
            _ when this == AfterContactWorkTime => onAfterContactWorkTime(),
            _ when this == QueuedTime => onQueuedTime(),
            _ when this == AbandonTime => onAbandonTime(),
            _ when this == QueueAnswerTime => onQueueAnswerTime(),
            _ when this == HoldTime => onHoldTime(),
            _ when this == InteractionTime => onInteractionTime(),
            _ when this == InteractionAndHoldTime => onInteractionAndHoldTime(),
            _ when this == ServiceLevel => onServiceLevel(),
            _ => otherwise(Value)
        };

    public void Match(Action onContactsQueued,
        Action onContactsHandled,
        Action onContactsAbandoned,
        Action onContactsConsulted,
        Action onContactsAgentHungUpFirst,
        Action onContactsHandledIncoming,
        Action onContactsHandledOutbound,
        Action onContactsHoldAbandons,
        Action onContactsTransferredIn,
        Action onContactsTransferredOut,
        Action onContactsTransferredInFromQueue,
        Action onContactsTransferredOutFromQueue,
        Action onContactsMissed,
        Action onCallbackContactsHandled,
        Action onApiContactsHandled,
        Action onOccupancy,
        Action onHandleTime,
        Action onAfterContactWorkTime,
        Action onQueuedTime,
        Action onAbandonTime,
        Action onQueueAnswerTime,
        Action onHoldTime,
        Action onInteractionTime,
        Action onInteractionAndHoldTime,
        Action onServiceLevel,
        Action<string> otherwise)
    {
        if (this == ContactsQueued) onContactsQueued();
        else if (this == ContactsHandled) onContactsHandled();
        else if (this == ContactsAbandoned) onContactsAbandoned();
        else if (this == ContactsConsulted) onContactsConsulted();
        else if (this == ContactsAgentHungUpFirst) onContactsAgentHungUpFirst();
        else if (this == ContactsHandledIncoming) onContactsHandledIncoming();
        else if (this == ContactsHandledOutbound) onContactsHandledOutbound();
        else if (this == ContactsHoldAbandons) onContactsHoldAbandons();
        else if (this == ContactsTransferredIn) onContactsTransferredIn();
        else if (this == ContactsTransferredOut) onContactsTransferredOut();
        else if (this == ContactsTransferredInFromQueue) onContactsTransferredInFromQueue();
        else if (this == ContactsTransferredOutFromQueue) onContactsTransferredOutFromQueue();
        else if (this == ContactsMissed) onContactsMissed();
        else if (this == CallbackContactsHandled) onCallbackContactsHandled();
        else if (this == ApiContactsHandled) onApiContactsHandled();
        else if (this == Occupancy) onOccupancy();
        else if (this == HandleTime) onHandleTime();
        else if (this == AfterContactWorkTime) onAfterContactWorkTime();
        else if (this == QueuedTime) onQueuedTime();
        else if (this == AbandonTime) onAbandonTime();
        else if (this == QueueAnswerTime) onQueueAnswerTime();
        else if (this == HoldTime) onHoldTime();
        else if (this == InteractionTime) onInteractionTime();
        else if (this == InteractionAndHoldTime) onInteractionAndHoldTime();
        else if (this == ServiceLevel) onServiceLevel();
        else otherwise(Value);
    }
}
