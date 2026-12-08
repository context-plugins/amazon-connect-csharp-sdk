using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RedactionConfiguration
{
    /// <summary>
    /// Controls whether redaction is applied to the analytics output. Valid values: Enable | Disable.
    /// </summary>
    [JsonPropertyName("Behavior")]
    public required Behavior Behavior
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The redaction output policy that determines which versions of the transcript are stored. Valid values: None | RedactedOnly | RedactedAndOriginal.
    /// </summary>
    [JsonPropertyName("Policy")]
    public required Policy Policy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of PII entity types to redact from the transcript (for example, NAME, ADDRESS, CREDIT_DEBIT_NUMBER).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Entities")]
    public IReadOnlyList<string>? Entities { get; init; }

    /// <summary>
    /// The masking mode that determines how redacted content is replaced in the output. Valid values: PII (replaces with the literal string [PII]) | EntityType (replaces with the entity type name, for example [NAME]).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaskMode")]
    public MaskMode? MaskMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RedactionConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Behavior.ValueEquals(other.Behavior)
            && Policy.ValueEquals(other.Policy)
            && Entities.ValueEquals(other.Entities)
            && MaskMode.ValueEquals(other.MaskMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Behavior);
        hash.AddValue(Policy);
        hash.AddValue(Entities);
        hash.AddValue(MaskMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
