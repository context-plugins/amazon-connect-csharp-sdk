using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ContactDeleteRequest
{
    /// <summary>
    /// The categories of PII to redact from the contact. Specify one or more of the following values: CUSTOMER_ENDPOINT – The customer's contact endpoint. ADDITIONAL_EMAIL_RECIPIENTS – Additional recipients on an email contact (email channel only). EMAIL_SUBJECT – The subject line of an email contact (email channel only).
    /// </summary>
    [JsonPropertyName("ContactFields")]
    public required IReadOnlyList<ContactField> ContactFields
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactDeleteRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContactFields.ValueEquals(other.ContactFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContactFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
