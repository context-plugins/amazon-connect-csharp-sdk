using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The current status of the data table. One of PUBLISHED or SAVED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServiceDataTablesApi>))]
public sealed class StatusAmazonConnectServiceDataTablesApi : OpenStringEnum<StatusAmazonConnectServiceDataTablesApi>
{
    private StatusAmazonConnectServiceDataTablesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServiceDataTablesApi Published = new("PUBLISHED");

    public TResult Match<TResult>(Func<TResult> onPublished, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Published => onPublished(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublished, Action<string> otherwise)
    {
        if (this == Published) onPublished();
        else otherwise(Value);
    }
}
