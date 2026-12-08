using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Type of the evaluation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EvaluationType>))]
public sealed class EvaluationType : OpenStringEnum<EvaluationType>
{
    private EvaluationType(string value) : base(value)
    {
    }

    public static readonly EvaluationType Standard = new("STANDARD");

    public static readonly EvaluationType Calibration = new("CALIBRATION");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onCalibration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Calibration => onCalibration(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onCalibration, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Calibration) onCalibration();
        else otherwise(Value);
    }
}
