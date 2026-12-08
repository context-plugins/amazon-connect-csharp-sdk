using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsRequestUpdateDomain
{
    /// <summary>
    /// The default number of days until the data within the domain expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultExpirationDays")]
    public int? DefaultExpirationDays { get; init; }

    /// <summary>
    /// The default encryption key, which is an AWS managed key, is used when no specific type of encryption key is specified. It is used to encrypt all data before it is placed in permanent or semi-permanent storage. If specified as an empty string, it will clear any existing value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultEncryptionKey")]
    public string? DefaultEncryptionKey { get; init; }

    /// <summary>
    /// The URL of the SQS dead letter queue, which is used for reporting errors associated with ingesting data from third party applications. If specified as an empty string, it will clear any existing value. You must set up a policy on the DeadLetterQueue for the SendMessage operation to enable Amazon Connect Customer Profiles to send messages to the DeadLetterQueue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeadLetterQueueUrl")]
    public string? DeadLetterQueueUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Matching")]
    public MatchingRequest? Matching { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleBasedMatching")]
    public RuleBasedMatchingRequest? RuleBasedMatching { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataStore")]
    public DataStoreRequest? DataStore { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource.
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

    public virtual bool Equals(DomainsRequestUpdateDomain? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DefaultExpirationDays.ValueEquals(other.DefaultExpirationDays)
            && DefaultEncryptionKey.ValueEquals(other.DefaultEncryptionKey)
            && DeadLetterQueueUrl.ValueEquals(other.DeadLetterQueueUrl)
            && Matching.ValueEquals(other.Matching)
            && RuleBasedMatching.ValueEquals(other.RuleBasedMatching)
            && DataStore.ValueEquals(other.DataStore)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DefaultExpirationDays);
        hash.AddValue(DefaultEncryptionKey);
        hash.AddValue(DeadLetterQueueUrl);
        hash.AddValue(Matching);
        hash.AddValue(RuleBasedMatching);
        hash.AddValue(DataStore);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
