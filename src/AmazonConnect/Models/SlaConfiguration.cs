using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record SlaConfiguration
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
    /// Status of an SLA.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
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
    /// Represents a list of target field values for the fieldId specified in SlaConfiguration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetFieldValues")]
    public IReadOnlyList<CasesFieldValueUnion>? TargetFieldValues { get; init; }

    /// <summary>
    /// Target time by which an SLA should be completed.
    /// </summary>
    [JsonPropertyName("targetTime")]
    public required DateTimeOffset TargetTime { get; init; }

    /// <summary>
    /// Time at which an SLA was completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completionTime")]
    public DateTimeOffset? CompletionTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SlaConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && Status.ValueEquals(other.Status)
            && FieldId.ValueEquals(other.FieldId)
            && TargetFieldValues.ValueEquals(other.TargetFieldValues)
            && TargetTime.ValueEquals(other.TargetTime)
            && CompletionTime.ValueEquals(other.CompletionTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(Status);
        hash.AddValue(FieldId);
        hash.AddValue(TargetFieldValues);
        hash.AddValue(TargetTime);
        hash.AddValue(CompletionTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
