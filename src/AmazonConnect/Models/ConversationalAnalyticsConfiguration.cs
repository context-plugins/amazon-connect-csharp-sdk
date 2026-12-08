using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ConversationalAnalyticsConfiguration
{
    /// <summary>
    /// Specifies whether conversational analytics is enabled for the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The language locale that conversational analytics uses to analyze the contact (for example, en-US).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LanguageLocale")]
    public string? LanguageLocale { get; init; }

    /// <summary>
    /// The language locales that conversational analytics uses to analyze the contact (for example, en-US and es-ES).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LanguageLocales")]
    public IReadOnlyList<string>? LanguageLocales { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChannelConfiguration")]
    public ContactLensChannelConfiguration? ChannelConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedactionConfiguration")]
    public ContactLensRedactionConfiguration? RedactionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SummaryConfiguration")]
    public ContactLensSummaryConfiguration? SummaryConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SentimentConfiguration")]
    public ContactLensSentimentConfiguration? SentimentConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConversationalAnalyticsConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Enabled.ValueEquals(other.Enabled)
            && LanguageLocale.ValueEquals(other.LanguageLocale)
            && LanguageLocales.ValueEquals(other.LanguageLocales)
            && ChannelConfiguration.ValueEquals(other.ChannelConfiguration)
            && RedactionConfiguration.ValueEquals(other.RedactionConfiguration)
            && SummaryConfiguration.ValueEquals(other.SummaryConfiguration)
            && SentimentConfiguration.ValueEquals(other.SentimentConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Enabled);
        hash.AddValue(LanguageLocale);
        hash.AddValue(LanguageLocales);
        hash.AddValue(ChannelConfiguration);
        hash.AddValue(RedactionConfiguration);
        hash.AddValue(SummaryConfiguration);
        hash.AddValue(SentimentConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
