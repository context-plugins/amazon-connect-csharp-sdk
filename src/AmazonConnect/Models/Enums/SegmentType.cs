using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SegmentType>))]
public sealed class SegmentType : OpenStringEnum<SegmentType>
{
    private SegmentType(string value) : base(value)
    {
    }

    public static readonly SegmentType Transcript = new("Transcript");

    public static readonly SegmentType Categories = new("Categories");

    public static readonly SegmentType Issues = new("Issues");

    public static readonly SegmentType Event = new("Event");

    public static readonly SegmentType Attachments = new("Attachments");

    public static readonly SegmentType PostContactSummary = new("PostContactSummary");

    public static readonly SegmentType ExtractedInformation = new("ExtractedInformation");

    public TResult Match<TResult>(Func<TResult> onTranscript,
        Func<TResult> onCategories,
        Func<TResult> onIssues,
        Func<TResult> onEvent,
        Func<TResult> onAttachments,
        Func<TResult> onPostContactSummary,
        Func<TResult> onExtractedInformation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Transcript => onTranscript(),
            _ when this == Categories => onCategories(),
            _ when this == Issues => onIssues(),
            _ when this == Event => onEvent(),
            _ when this == Attachments => onAttachments(),
            _ when this == PostContactSummary => onPostContactSummary(),
            _ when this == ExtractedInformation => onExtractedInformation(),
            _ => otherwise(Value)
        };

    public void Match(Action onTranscript,
        Action onCategories,
        Action onIssues,
        Action onEvent,
        Action onAttachments,
        Action onPostContactSummary,
        Action onExtractedInformation,
        Action<string> otherwise)
    {
        if (this == Transcript) onTranscript();
        else if (this == Categories) onCategories();
        else if (this == Issues) onIssues();
        else if (this == Event) onEvent();
        else if (this == Attachments) onAttachments();
        else if (this == PostContactSummary) onPostContactSummary();
        else if (this == ExtractedInformation) onExtractedInformation();
        else otherwise(Value);
    }
}
