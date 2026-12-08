using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The scoring mode of the evaluation form.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode QuestionOnly = new("QUESTION_ONLY");

    public static readonly Mode SectionOnly = new("SECTION_ONLY");

    public static readonly Mode PointsBased = new("POINTS_BASED");

    public TResult Match<TResult>(Func<TResult> onQuestionOnly,
        Func<TResult> onSectionOnly,
        Func<TResult> onPointsBased,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == QuestionOnly => onQuestionOnly(),
            _ when this == SectionOnly => onSectionOnly(),
            _ when this == PointsBased => onPointsBased(),
            _ => otherwise(Value)
        };

    public void Match(Action onQuestionOnly, Action onSectionOnly, Action onPointsBased, Action<string> otherwise)
    {
        if (this == QuestionOnly) onQuestionOnly();
        else if (this == SectionOnly) onSectionOnly();
        else if (this == PointsBased) onPointsBased();
        else otherwise(Value);
    }
}
