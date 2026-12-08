using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record SlaInputConfiguration
{
    /// <summary>
    /// Name of an SLA.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of SLA.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unique identifier of a field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldId")]
    public string? FieldId { get; init; }

    /// <summary>
    /// Represents a list of target field values for the fieldId specified in SlaInputConfiguration. The SLA is considered met if any one of these target field values matches the actual field value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetFieldValues")]
    public IReadOnlyList<CasesFieldValueUnion>? TargetFieldValues { get; init; }

    /// <summary>
    /// Target duration in minutes within which an SLA should be completed.
    /// </summary>
    [JsonPropertyName("targetSlaMinutes")]
    public required int TargetSlaMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SlaInputConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && FieldId.ValueEquals(other.FieldId)
            && TargetFieldValues.ValueEquals(other.TargetFieldValues)
            && TargetSlaMinutes.ValueEquals(other.TargetSlaMinutes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(FieldId);
        hash.AddValue(TargetFieldValues);
        hash.AddValue(TargetSlaMinutes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
