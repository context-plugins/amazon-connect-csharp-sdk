using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactLensRedactionConfiguration
{
    /// <summary>
    /// Specifies whether redaction is enabled for sensitive data, such as personal information, in the conversational analytics output. Valid values: Enable – Redaction is applied according to the other values in this object. Disable – Redaction is not applied, and all other values in this object are ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Behavior")]
    public string? Behavior { get; init; }

    /// <summary>
    /// The redaction policy that determines which versions of the transcript are stored. Valid values: None – No redaction is applied. RedactedOnly – Only the redacted transcript is stored. RedactedAndOriginal – Both the redacted and the original transcript are stored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Policy")]
    public string? Policy { get; init; }

    /// <summary>
    /// The entity types to redact from the transcript (for example, NAME, EMAIL, ADDRESS).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Entities")]
    public IReadOnlyList<string>? Entities { get; init; }

    /// <summary>
    /// How sensitive information is masked in the transcript. Valid values: PII – All redacted entities are replaced with the [PII] string. EntityType – All redacted entities are replaced with the label of the entity. For example, when the EMAIL entity is configured for redaction, emails in the transcript are replaced with the [EMAIL] string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaskMode")]
    public string? MaskMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactLensRedactionConfiguration? other)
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
