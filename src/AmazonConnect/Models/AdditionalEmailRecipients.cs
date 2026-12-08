using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AdditionalEmailRecipients
{
    /// <summary>
    /// List of additional TO email recipients for an email contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ToList")]
    public IReadOnlyList<EmailRecipient>? ToList { get; init; }

    /// <summary>
    /// List of additional CC email recipients for an email contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CcList")]
    public IReadOnlyList<EmailRecipient>? CcList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AdditionalEmailRecipients? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ToList.ValueEquals(other.ToList)
            && CcList.ValueEquals(other.CcList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ToList);
        hash.AddValue(CcList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
