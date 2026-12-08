using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of connector, such as Salesforce, Marketo, and so on.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectorType>))]
public sealed class ConnectorType : OpenStringEnum<ConnectorType>
{
    private ConnectorType(string value) : base(value)
    {
    }

    public static readonly ConnectorType Salesforce = new("Salesforce");

    public static readonly ConnectorType Marketo = new("Marketo");

    public static readonly ConnectorType Zendesk = new("Zendesk");

    public static readonly ConnectorType Servicenow = new("Servicenow");

    public static readonly ConnectorType S3 = new("S3");

    public TResult Match<TResult>(Func<TResult> onSalesforce,
        Func<TResult> onMarketo,
        Func<TResult> onZendesk,
        Func<TResult> onServicenow,
        Func<TResult> onS3,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Salesforce => onSalesforce(),
            _ when this == Marketo => onMarketo(),
            _ when this == Zendesk => onZendesk(),
            _ when this == Servicenow => onServicenow(),
            _ when this == S3 => onS3(),
            _ => otherwise(Value)
        };

    public void Match(Action onSalesforce,
        Action onMarketo,
        Action onZendesk,
        Action onServicenow,
        Action onS3,
        Action<string> otherwise)
    {
        if (this == Salesforce) onSalesforce();
        else if (this == Marketo) onMarketo();
        else if (this == Zendesk) onZendesk();
        else if (this == Servicenow) onServicenow();
        else if (this == S3) onS3();
        else otherwise(Value);
    }
}
