using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ContactField>))]
public sealed class ContactField : OpenStringEnum<ContactField>
{
    private ContactField(string value) : base(value)
    {
    }

    public static readonly ContactField CustomerEndpoint = new("CUSTOMER_ENDPOINT");

    public static readonly ContactField AdditionalEmailRecipients = new("ADDITIONAL_EMAIL_RECIPIENTS");

    public static readonly ContactField EmailSubject = new("EMAIL_SUBJECT");

    public TResult Match<TResult>(Func<TResult> onCustomerEndpoint,
        Func<TResult> onAdditionalEmailRecipients,
        Func<TResult> onEmailSubject,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CustomerEndpoint => onCustomerEndpoint(),
            _ when this == AdditionalEmailRecipients => onAdditionalEmailRecipients(),
            _ when this == EmailSubject => onEmailSubject(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomerEndpoint,
        Action onAdditionalEmailRecipients,
        Action onEmailSubject,
        Action<string> otherwise)
    {
        if (this == CustomerEndpoint) onCustomerEndpoint();
        else if (this == AdditionalEmailRecipients) onAdditionalEmailRecipients();
        else if (this == EmailSubject) onEmailSubject();
        else otherwise(Value);
    }
}
