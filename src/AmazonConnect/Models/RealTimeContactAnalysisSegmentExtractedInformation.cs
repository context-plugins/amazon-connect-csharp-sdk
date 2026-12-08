using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record RealTimeContactAnalysisSegmentExtractedInformation
{
    /// <summary>
    /// The identifier of the extraction definition that produced this result.
    /// </summary>
    [JsonPropertyName("ExtractionDefinitionId")]
    public required string ExtractionDefinitionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the extraction definition that produced this result.
    /// </summary>
    [JsonPropertyName("ExtractionDefinitionName")]
    public required string ExtractionDefinitionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display label of the extraction definition that produced this result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtractionDefinitionDisplayLabel")]
    public string? ExtractionDefinitionDisplayLabel { get; init; }

    /// <summary>
    /// The list of values extracted from the conversation for this extraction definition. This field is empty when a FailureCode is present.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtractedValues")]
    public IReadOnlyList<RealTimeContactAnalysisExtractedInformationValue>? ExtractedValues { get; init; }

    /// <summary>
    /// If the information failed to be extracted, one of the following failure codes occurs: QUOTA_EXCEEDED: The number of concurrent analytics jobs reached your service quota. INSUFFICIENT_CONVERSATION_CONTENT: Information extraction requires a conversation with at least one turn from each participant. FAILED_SAFETY_GUIDELINES: The extracted information cannot be provided because it failed to meet system safety guidelines. INTERNAL_ERROR: Internal system error. MAX_PACKAGE_FEATURE_ONLY: Information extraction is only available in Amazon Connect Customer instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureCode")]
    public FailureCodeRealTimeContactAnalysisSegmentExtractedInformation? FailureCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RealTimeContactAnalysisSegmentExtractedInformation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExtractionDefinitionId.ValueEquals(other.ExtractionDefinitionId)
            && ExtractionDefinitionName.ValueEquals(other.ExtractionDefinitionName)
            && ExtractionDefinitionDisplayLabel.ValueEquals(other.ExtractionDefinitionDisplayLabel)
            && ExtractedValues.ValueEquals(other.ExtractedValues)
            && FailureCode.ValueEquals(other.FailureCode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExtractionDefinitionId);
        hash.AddValue(ExtractionDefinitionName);
        hash.AddValue(ExtractionDefinitionDisplayLabel);
        hash.AddValue(ExtractedValues);
        hash.AddValue(FailureCode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
