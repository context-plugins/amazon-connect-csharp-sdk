using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SortByMetric>))]
public sealed class SortByMetric : OpenStringEnum<SortByMetric>
{
    private SortByMetric(string value) : base(value)
    {
    }

    public static readonly SortByMetric AgentsOnline = new("AGENTS_ONLINE");

    public static readonly SortByMetric AgentsAvailable = new("AGENTS_AVAILABLE");

    public static readonly SortByMetric AgentsOnCall = new("AGENTS_ON_CALL");

    public static readonly SortByMetric AgentsNonProductive = new("AGENTS_NON_PRODUCTIVE");

    public static readonly SortByMetric AgentsAfterContactWork = new("AGENTS_AFTER_CONTACT_WORK");

    public static readonly SortByMetric AgentsError = new("AGENTS_ERROR");

    public static readonly SortByMetric AgentsStaffed = new("AGENTS_STAFFED");

    public static readonly SortByMetric ContactsInQueue = new("CONTACTS_IN_QUEUE");

    public static readonly SortByMetric OldestContactAge = new("OLDEST_CONTACT_AGE");

    public static readonly SortByMetric ContactsScheduled = new("CONTACTS_SCHEDULED");

    public static readonly SortByMetric AgentsOnContact = new("AGENTS_ON_CONTACT");

    public static readonly SortByMetric SlotsActive = new("SLOTS_ACTIVE");

    public static readonly SortByMetric SlotsAvailable = new("SLOTS_AVAILABLE");

    public static readonly SortByMetric EstimatedWaitTime = new("ESTIMATED_WAIT_TIME");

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
