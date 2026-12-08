using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record TelephonyChannelSubtypeParameters
{
    [JsonPropertyName("destinationPhoneNumber")]
    public required string DestinationPhoneNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("attributes")]
    public required IReadOnlyDictionary<string, string> Attributes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectSourcePhoneNumber")]
    public string? ConnectSourcePhoneNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answerMachineDetectionConfig")]
    public ConnectCampaignsAnswerMachineDetectionConfig? AnswerMachineDetectionConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ringTimeout")]
    public int? RingTimeout { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TelephonyChannelSubtypeParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationPhoneNumber.ValueEquals(other.DestinationPhoneNumber)
            && Attributes.ValueEquals(other.Attributes)
            && ConnectSourcePhoneNumber.ValueEquals(other.ConnectSourcePhoneNumber)
            && AnswerMachineDetectionConfig.ValueEquals(other.AnswerMachineDetectionConfig)
            && RingTimeout.ValueEquals(other.RingTimeout)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationPhoneNumber);
        hash.AddValue(Attributes);
        hash.AddValue(ConnectSourcePhoneNumber);
        hash.AddValue(AnswerMachineDetectionConfig);
        hash.AddValue(RingTimeout);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
