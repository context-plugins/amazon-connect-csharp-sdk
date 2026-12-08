using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record NullableAdditionalRecipients
{
    /// <summary>
    /// The additional CC email address recipients. You can specify up to 50 addresses. Provide an empty list to clear the existing CC recipients.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CcEmailAddresses")]
    public IReadOnlyList<EmailAddressInfo>? CcEmailAddresses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NullableAdditionalRecipients? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CcEmailAddresses.ValueEquals(other.CcEmailAddresses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CcEmailAddresses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
