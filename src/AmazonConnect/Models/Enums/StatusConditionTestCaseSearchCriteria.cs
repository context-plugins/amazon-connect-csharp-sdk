using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the test case.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusConditionTestCaseSearchCriteria>))]
public sealed class StatusConditionTestCaseSearchCriteria : OpenStringEnum<StatusConditionTestCaseSearchCriteria>
{
    private StatusConditionTestCaseSearchCriteria(string value) : base(value)
    {
    }

    public static readonly StatusConditionTestCaseSearchCriteria Published = new("PUBLISHED");

    public static readonly StatusConditionTestCaseSearchCriteria Saved = new("SAVED");

    public TResult Match<TResult>(Func<TResult> onPublished, Func<TResult> onSaved, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Published => onPublished(),
            _ when this == Saved => onSaved(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublished, Action onSaved, Action<string> otherwise)
    {
        if (this == Published) onPublished();
        else if (this == Saved) onSaved();
        else otherwise(Value);
    }
}
