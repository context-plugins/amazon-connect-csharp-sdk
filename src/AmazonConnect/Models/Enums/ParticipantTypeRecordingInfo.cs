using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Information about the conversation participant, whether they are an agent or contact. The participant types are as follows: All Manager Agent Customer Thirdparty Supervisor
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParticipantTypeRecordingInfo>))]
public sealed class ParticipantTypeRecordingInfo : OpenStringEnum<ParticipantTypeRecordingInfo>
{
    private ParticipantTypeRecordingInfo(string value) : base(value)
    {
    }

    public static readonly ParticipantTypeRecordingInfo All = new("ALL");

    public static readonly ParticipantTypeRecordingInfo Manager = new("MANAGER");

    public static readonly ParticipantTypeRecordingInfo Agent = new("AGENT");

    public static readonly ParticipantTypeRecordingInfo Customer = new("CUSTOMER");

    public static readonly ParticipantTypeRecordingInfo Thirdparty = new("THIRDPARTY");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onManager,
        Func<TResult> onAgent,
        Func<TResult> onCustomer,
        Func<TResult> onThirdparty,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Manager => onManager(),
            _ when this == Agent => onAgent(),
            _ when this == Customer => onCustomer(),
            _ when this == Thirdparty => onThirdparty(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onManager,
        Action onAgent,
        Action onCustomer,
        Action onThirdparty,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Manager) onManager();
        else if (this == Agent) onAgent();
        else if (this == Customer) onCustomer();
        else if (this == Thirdparty) onThirdparty();
        else otherwise(Value);
    }
}
