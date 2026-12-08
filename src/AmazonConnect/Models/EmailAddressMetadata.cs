using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EmailAddressMetadata
{
    /// <summary>
    /// The identifier of the email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailAddressId")]
    public string? EmailAddressId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailAddressArn")]
    public string? EmailAddressArn { get; init; }

    /// <summary>
    /// The email address, including the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailAddress")]
    public string? EmailAddress { get; init; }

    /// <summary>
    /// The description of the email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The display name of email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// A list of alias configurations for this email address, showing which email addresses forward to this primary address. Each configuration contains the email address ID of an alias that forwards emails to this address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AliasConfigurations")]
    public IReadOnlyList<AliasConfiguration>? AliasConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EmailAddressMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EmailAddressId.ValueEquals(other.EmailAddressId)
            && EmailAddressArn.ValueEquals(other.EmailAddressArn)
            && EmailAddress.ValueEquals(other.EmailAddress)
            && Description.ValueEquals(other.Description)
            && DisplayName.ValueEquals(other.DisplayName)
            && AliasConfigurations.ValueEquals(other.AliasConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EmailAddressId);
        hash.AddValue(EmailAddressArn);
        hash.AddValue(EmailAddress);
        hash.AddValue(Description);
        hash.AddValue(DisplayName);
        hash.AddValue(AliasConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
