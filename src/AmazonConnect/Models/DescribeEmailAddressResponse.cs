using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DescribeEmailAddressResponse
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
    /// The display name of email address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// The description of the email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The email address creation timestamp in ISO 8601 Datetime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTimestamp")]
    public string? CreateTimestamp { get; init; }

    /// <summary>
    /// The email address last modification timestamp in ISO 8601 Datetime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModifiedTimestamp")]
    public string? ModifiedTimestamp { get; init; }

    /// <summary>
    /// A list of alias configurations associated with this email address. Contains details about email addresses that forward to this primary email address. The list can contain at most one alias configuration per email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AliasConfigurations")]
    public IReadOnlyList<AliasConfiguration>? AliasConfigurations { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource. For example, { "Tags": {"key1":"value1", "key2":"value2"} }.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeEmailAddressResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EmailAddressId.ValueEquals(other.EmailAddressId)
            && EmailAddressArn.ValueEquals(other.EmailAddressArn)
            && EmailAddress.ValueEquals(other.EmailAddress)
            && DisplayName.ValueEquals(other.DisplayName)
            && Description.ValueEquals(other.Description)
            && CreateTimestamp.ValueEquals(other.CreateTimestamp)
            && ModifiedTimestamp.ValueEquals(other.ModifiedTimestamp)
            && AliasConfigurations.ValueEquals(other.AliasConfigurations)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EmailAddressId);
        hash.AddValue(EmailAddressArn);
        hash.AddValue(EmailAddress);
        hash.AddValue(DisplayName);
        hash.AddValue(Description);
        hash.AddValue(CreateTimestamp);
        hash.AddValue(ModifiedTimestamp);
        hash.AddValue(AliasConfigurations);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
