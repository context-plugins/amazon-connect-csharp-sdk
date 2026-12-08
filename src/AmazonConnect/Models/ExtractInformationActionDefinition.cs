using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ExtractInformationActionDefinition
{
    /// <summary>
    /// The list of extraction definition identifiers that specify what data to extract.
    /// </summary>
    [JsonPropertyName("RulesExtractionDefinitions")]
    public required IReadOnlyList<RulesExtractionDefinitionIdentifier> RulesExtractionDefinitions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExtractInformationActionDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RulesExtractionDefinitions.ValueEquals(other.RulesExtractionDefinitions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RulesExtractionDefinitions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
