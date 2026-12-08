using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ProfileGetDomainResponse
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The default number of days until the data within the domain expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultExpirationDays")]
    public int? DefaultExpirationDays { get; init; }

    /// <summary>
    /// The default encryption key, which is an AWS managed key, is used when no specific type of encryption key is specified. It is used to encrypt all data before it is placed in permanent or semi-permanent storage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultEncryptionKey")]
    public string? DefaultEncryptionKey { get; init; }

    /// <summary>
    /// The URL of the SQS dead letter queue, which is used for reporting errors associated with ingesting data from third party applications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeadLetterQueueUrl")]
    public string? DeadLetterQueueUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Stats")]
    public DomainStats? Stats { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Matching")]
    public MatchingResponse? Matching { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleBasedMatching")]
    public RuleBasedMatchingResponse? RuleBasedMatching { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataStore")]
    public DataStoreResponse? DataStore { get; init; }

    /// <summary>
    /// The timestamp of when the domain was created.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when the domain was most recently edited.
    /// </summary>
    [JsonPropertyName("LastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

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

    public virtual bool Equals(ProfileGetDomainResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainName.ValueEquals(other.DomainName)
            && DefaultExpirationDays.ValueEquals(other.DefaultExpirationDays)
            && DefaultEncryptionKey.ValueEquals(other.DefaultEncryptionKey)
            && DeadLetterQueueUrl.ValueEquals(other.DeadLetterQueueUrl)
            && Stats.ValueEquals(other.Stats)
            && Matching.ValueEquals(other.Matching)
            && RuleBasedMatching.ValueEquals(other.RuleBasedMatching)
            && DataStore.ValueEquals(other.DataStore)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainName);
        hash.AddValue(DefaultExpirationDays);
        hash.AddValue(DefaultEncryptionKey);
        hash.AddValue(DeadLetterQueueUrl);
        hash.AddValue(Stats);
        hash.AddValue(Matching);
        hash.AddValue(RuleBasedMatching);
        hash.AddValue(DataStore);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
