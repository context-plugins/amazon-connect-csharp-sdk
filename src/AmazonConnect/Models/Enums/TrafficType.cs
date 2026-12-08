using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Denotes the class of traffic. Calls with different traffic types are handled differently by Connect Customer. The default value is GENERAL. Use CAMPAIGN if EnableAnswerMachineDetection is set to true. For all other cases, use GENERAL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrafficType>))]
public sealed class TrafficType : OpenStringEnum<TrafficType>
{
    private TrafficType(string value) : base(value)
    {
    }

    public static readonly TrafficType General = new("GENERAL");

    public static readonly TrafficType Campaign = new("CAMPAIGN");

    public TResult Match<TResult>(Func<TResult> onGeneral, Func<TResult> onCampaign, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == General => onGeneral(),
            _ when this == Campaign => onCampaign(),
            _ => otherwise(Value)
        };

    public void Match(Action onGeneral, Action onCampaign, Action<string> otherwise)
    {
        if (this == General) onGeneral();
        else if (this == Campaign) onCampaign();
        else otherwise(Value);
    }
}
