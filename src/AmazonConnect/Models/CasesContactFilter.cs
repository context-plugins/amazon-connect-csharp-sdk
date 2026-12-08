using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CasesContactFilter
{
    /// <summary>
    /// A list of channels to filter on for related items of type Contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("channel")]
    public IReadOnlyList<string>? Channel { get; init; }

    /// <summary>
    /// A unique identifier of a contact in Connect Customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactArn")]
    public string? ContactArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CasesContactFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Channel.ValueEquals(other.Channel)
            && ContactArn.ValueEquals(other.ContactArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Channel);
        hash.AddValue(ContactArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
