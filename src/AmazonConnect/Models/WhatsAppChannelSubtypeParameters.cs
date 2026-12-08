using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record WhatsAppChannelSubtypeParameters
{
    [JsonPropertyName("destinationPhoneNumber")]
    public required string DestinationPhoneNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectSourcePhoneNumberArn")]
    public string? ConnectSourcePhoneNumberArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("templateArn")]
    public string? TemplateArn { get; init; }

    [JsonPropertyName("templateParameters")]
    public required IReadOnlyDictionary<string, string> TemplateParameters
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WhatsAppChannelSubtypeParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationPhoneNumber.ValueEquals(other.DestinationPhoneNumber)
            && ConnectSourcePhoneNumberArn.ValueEquals(other.ConnectSourcePhoneNumberArn)
            && TemplateArn.ValueEquals(other.TemplateArn)
            && TemplateParameters.ValueEquals(other.TemplateParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationPhoneNumber);
        hash.AddValue(ConnectSourcePhoneNumberArn);
        hash.AddValue(TemplateArn);
        hash.AddValue(TemplateParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
