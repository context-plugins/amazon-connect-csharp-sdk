using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record BooleanOperands
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("operandOne")]
    public required OperandOne OperandOne
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("operandTwo")]
    public required OperandTwo OperandTwo
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value of the outer rule if the condition evaluates to true.
    /// </summary>
    [JsonPropertyName("result")]
    public required bool Result { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
