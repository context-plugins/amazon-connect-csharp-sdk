using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Denotes the class of traffic. Only the CAMPAIGN traffic type is supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrafficTypeAmazonConnectServiceOperationsApi>))]
public sealed class TrafficTypeAmazonConnectServiceOperationsApi : OpenStringEnum<TrafficTypeAmazonConnectServiceOperationsApi>
{
    private TrafficTypeAmazonConnectServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly TrafficTypeAmazonConnectServiceOperationsApi General = new("GENERAL");

    public static readonly TrafficTypeAmazonConnectServiceOperationsApi Campaign = new("CAMPAIGN");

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
