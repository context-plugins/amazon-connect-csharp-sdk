using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Specifies the source connector type, such as Salesforce, ServiceNow, and Marketo. Indicates source of ingestion.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceConnectorType>))]
public sealed class SourceConnectorType : OpenStringEnum<SourceConnectorType>
{
    private SourceConnectorType(string value) : base(value)
    {
    }

    public static readonly SourceConnectorType Salesforce = new("Salesforce");

    public static readonly SourceConnectorType Marketo = new("Marketo");

    public static readonly SourceConnectorType Zendesk = new("Zendesk");

    public static readonly SourceConnectorType Servicenow = new("Servicenow");

    public static readonly SourceConnectorType S3 = new("S3");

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
