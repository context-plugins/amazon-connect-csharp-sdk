using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The name of the metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameCurrentMetric>))]
public sealed class NameCurrentMetric : OpenStringEnum<NameCurrentMetric>
{
    private NameCurrentMetric(string value) : base(value)
    {
    }

    public static readonly NameCurrentMetric AgentsOnline = new("AGENTS_ONLINE");

    public static readonly NameCurrentMetric AgentsAvailable = new("AGENTS_AVAILABLE");

    public static readonly NameCurrentMetric AgentsOnCall = new("AGENTS_ON_CALL");

    public static readonly NameCurrentMetric AgentsNonProductive = new("AGENTS_NON_PRODUCTIVE");

    public static readonly NameCurrentMetric AgentsAfterContactWork = new("AGENTS_AFTER_CONTACT_WORK");

    public static readonly NameCurrentMetric AgentsError = new("AGENTS_ERROR");

    public static readonly NameCurrentMetric AgentsStaffed = new("AGENTS_STAFFED");

    public static readonly NameCurrentMetric ContactsInQueue = new("CONTACTS_IN_QUEUE");

    public static readonly NameCurrentMetric OldestContactAge = new("OLDEST_CONTACT_AGE");

    public static readonly NameCurrentMetric ContactsScheduled = new("CONTACTS_SCHEDULED");

    public static readonly NameCurrentMetric AgentsOnContact = new("AGENTS_ON_CONTACT");

    public static readonly NameCurrentMetric SlotsActive = new("SLOTS_ACTIVE");

    public static readonly NameCurrentMetric SlotsAvailable = new("SLOTS_AVAILABLE");

    public static readonly NameCurrentMetric EstimatedWaitTime = new("ESTIMATED_WAIT_TIME");

    public TResult Match<TResult>(Func<TResult> onAgentsOnline,
        Func<TResult> onAgentsAvailable,
        Func<TResult> onAgentsOnCall,
        Func<TResult> onAgentsNonProductive,
        Func<TResult> onAgentsAfterContactWork,
        Func<TResult> onAgentsError,
        Func<TResult> onAgentsStaffed,
        Func<TResult> onContactsInQueue,
        Func<TResult> onOldestContactAge,
        Func<TResult> onContactsScheduled,
        Func<TResult> onAgentsOnContact,
        Func<TResult> onSlotsActive,
        Func<TResult> onSlotsAvailable,
        Func<TResult> onEstimatedWaitTime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AgentsOnline => onAgentsOnline(),
            _ when this == AgentsAvailable => onAgentsAvailable(),
            _ when this == AgentsOnCall => onAgentsOnCall(),
            _ when this == AgentsNonProductive => onAgentsNonProductive(),
            _ when this == AgentsAfterContactWork => onAgentsAfterContactWork(),
            _ when this == AgentsError => onAgentsError(),
            _ when this == AgentsStaffed => onAgentsStaffed(),
            _ when this == ContactsInQueue => onContactsInQueue(),
            _ when this == OldestContactAge => onOldestContactAge(),
            _ when this == ContactsScheduled => onContactsScheduled(),
            _ when this == AgentsOnContact => onAgentsOnContact(),
            _ when this == SlotsActive => onSlotsActive(),
            _ when this == SlotsAvailable => onSlotsAvailable(),
            _ when this == EstimatedWaitTime => onEstimatedWaitTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onAgentsOnline,
        Action onAgentsAvailable,
        Action onAgentsOnCall,
        Action onAgentsNonProductive,
        Action onAgentsAfterContactWork,
        Action onAgentsError,
        Action onAgentsStaffed,
        Action onContactsInQueue,
        Action onOldestContactAge,
        Action onContactsScheduled,
        Action onAgentsOnContact,
        Action onSlotsActive,
        Action onSlotsAvailable,
        Action onEstimatedWaitTime,
        Action<string> otherwise)
    {
        if (this == AgentsOnline) onAgentsOnline();
        else if (this == AgentsAvailable) onAgentsAvailable();
        else if (this == AgentsOnCall) onAgentsOnCall();
        else if (this == AgentsNonProductive) onAgentsNonProductive();
        else if (this == AgentsAfterContactWork) onAgentsAfterContactWork();
        else if (this == AgentsError) onAgentsError();
        else if (this == AgentsStaffed) onAgentsStaffed();
        else if (this == ContactsInQueue) onContactsInQueue();
        else if (this == OldestContactAge) onOldestContactAge();
        else if (this == ContactsScheduled) onContactsScheduled();
        else if (this == AgentsOnContact) onAgentsOnContact();
        else if (this == SlotsActive) onSlotsActive();
        else if (this == SlotsAvailable) onSlotsAvailable();
        else if (this == EstimatedWaitTime) onEstimatedWaitTime();
        else otherwise(Value);
    }
}
