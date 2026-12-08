using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The name of the source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceTypeAmazonConnectServiceIntegrationAssociationsApi>))]
public sealed class SourceTypeAmazonConnectServiceIntegrationAssociationsApi : OpenStringEnum<SourceTypeAmazonConnectServiceIntegrationAssociationsApi>
{
    private SourceTypeAmazonConnectServiceIntegrationAssociationsApi(string value) : base(value)
    {
    }

    public static readonly SourceTypeAmazonConnectServiceIntegrationAssociationsApi Salesforce = new("SALESFORCE");

    public static readonly SourceTypeAmazonConnectServiceIntegrationAssociationsApi Zendesk = new("ZENDESK");

    public static readonly SourceTypeAmazonConnectServiceIntegrationAssociationsApi Cases = new("CASES");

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
