using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of the data source. This field is only required for the EVENT integration type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceTypeInstanceIntegrationAssociationsRequest>))]
public sealed class SourceTypeInstanceIntegrationAssociationsRequest : OpenStringEnum<SourceTypeInstanceIntegrationAssociationsRequest>
{
    private SourceTypeInstanceIntegrationAssociationsRequest(string value) : base(value)
    {
    }

    public static readonly SourceTypeInstanceIntegrationAssociationsRequest Salesforce = new("SALESFORCE");

    public static readonly SourceTypeInstanceIntegrationAssociationsRequest Zendesk = new("ZENDESK");

    public static readonly SourceTypeInstanceIntegrationAssociationsRequest Cases = new("CASES");

    public TResult Match<TResult>(Func<TResult> onSalesforce,
        Func<TResult> onZendesk,
        Func<TResult> onCases,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Salesforce => onSalesforce(),
            _ when this == Zendesk => onZendesk(),
            _ when this == Cases => onCases(),
            _ => otherwise(Value)
        };

    public void Match(Action onSalesforce, Action onZendesk, Action onCases, Action<string> otherwise)
    {
        if (this == Salesforce) onSalesforce();
        else if (this == Zendesk) onZendesk();
        else if (this == Cases) onCases();
        else otherwise(Value);
    }
}
