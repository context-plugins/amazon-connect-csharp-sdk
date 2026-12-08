using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateCaseActionDefinition
{
    /// <summary>
    /// An array of objects with Field ID and Value data.
    /// </summary>
    [JsonPropertyName("Fields")]
    public required IReadOnlyList<FieldValue> Fields
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier of a template.
    /// </summary>
    [JsonPropertyName("TemplateId")]
    public required string TemplateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateCaseActionDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Fields.ValueEquals(other.Fields)
            && TemplateId.ValueEquals(other.TemplateId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Fields);
        hash.AddValue(TemplateId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
