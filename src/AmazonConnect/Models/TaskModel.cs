using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record TaskModel
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectorOperator")]
    public ConnectorOperator? ConnectorOperator { get; init; }

    /// <summary>
    /// A field in a destination connector, or a field value against which Amazon AppFlow validates a source field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationField")]
    public string? DestinationField { get; init; }

    /// <summary>
    /// The source fields to which a particular task is applied.
    /// </summary>
    [JsonPropertyName("SourceFields")]
    public required IReadOnlyList<string> SourceFields
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A map used to store task-related information. The service looks for particular information based on the TaskType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskProperties")]
    public IReadOnlyDictionary<string, string>? TaskProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Specifies the particular task implementation that Amazon AppFlow performs.
    /// </summary>
    [JsonPropertyName("TaskType")]
    public required TaskType TaskType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TaskModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectorOperator.ValueEquals(other.ConnectorOperator)
            && DestinationField.ValueEquals(other.DestinationField)
            && SourceFields.ValueEquals(other.SourceFields)
            && TaskProperties.ValueEquals(other.TaskProperties)
            && TaskType.ValueEquals(other.TaskType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectorOperator);
        hash.AddValue(DestinationField);
        hash.AddValue(SourceFields);
        hash.AddValue(TaskProperties);
        hash.AddValue(TaskType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
