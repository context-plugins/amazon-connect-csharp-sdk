using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Relationship between all specified search keys that will be used to search for profiles. This includes the required KeyName and Values parameters as well as any key-value(s) pairs specified in the AdditionalSearchKeys list. This parameter influences which profiles will be returned in the response in the following manner: AND - The response only includes profiles that match all of the search keys. OR - The response includes profiles that match at least one of the search keys. The OR relationship is the default behavior if this parameter is not included in the request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogicalOperatorAmazonConnectServiceProfilesApi>))]
public sealed class LogicalOperatorAmazonConnectServiceProfilesApi : OpenStringEnum<LogicalOperatorAmazonConnectServiceProfilesApi>
{
    private LogicalOperatorAmazonConnectServiceProfilesApi(string value) : base(value)
    {
    }

    public static readonly LogicalOperatorAmazonConnectServiceProfilesApi And = new("AND");

    public static readonly LogicalOperatorAmazonConnectServiceProfilesApi Or = new("OR");

    public TResult Match<TResult>(Func<TResult> onAnd, Func<TResult> onOr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == And => onAnd(),
            _ when this == Or => onOr(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnd, Action onOr, Action<string> otherwise)
    {
        if (this == And) onAnd();
        else if (this == Or) onOr();
        else otherwise(Value);
    }
}
