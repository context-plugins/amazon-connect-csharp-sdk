using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Display format for the multi-select question.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DisplayAsEvaluationFormMultiSelectQuestionProperties>))]
public sealed class DisplayAsEvaluationFormMultiSelectQuestionProperties : OpenStringEnum<DisplayAsEvaluationFormMultiSelectQuestionProperties>
{
    private DisplayAsEvaluationFormMultiSelectQuestionProperties(string value) : base(value)
    {
    }

    public static readonly DisplayAsEvaluationFormMultiSelectQuestionProperties Dropdown = new("DROPDOWN");

    public static readonly DisplayAsEvaluationFormMultiSelectQuestionProperties Checkbox = new("CHECKBOX");

    public TResult Match<TResult>(Func<TResult> onDropdown,
        Func<TResult> onCheckbox,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Dropdown => onDropdown(),
            _ when this == Checkbox => onCheckbox(),
            _ => otherwise(Value)
        };

    public void Match(Action onDropdown, Action onCheckbox, Action<string> otherwise)
    {
        if (this == Dropdown) onDropdown();
        else if (this == Checkbox) onCheckbox();
        else otherwise(Value);
    }
}
