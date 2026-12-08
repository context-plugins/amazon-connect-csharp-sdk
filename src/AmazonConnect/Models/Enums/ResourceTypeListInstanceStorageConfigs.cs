using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ResourceTypeListInstanceStorageConfigs>))]
public sealed class ResourceTypeListInstanceStorageConfigs : OpenStringEnum<ResourceTypeListInstanceStorageConfigs>
{
    private ResourceTypeListInstanceStorageConfigs(string value) : base(value)
    {
    }

    public static readonly ResourceTypeListInstanceStorageConfigs ChatTranscripts = new("CHAT_TRANSCRIPTS");

    public static readonly ResourceTypeListInstanceStorageConfigs CallRecordings = new("CALL_RECORDINGS");

    public static readonly ResourceTypeListInstanceStorageConfigs ScheduledReports = new("SCHEDULED_REPORTS");

    public static readonly ResourceTypeListInstanceStorageConfigs MediaStreams = new("MEDIA_STREAMS");

    public static readonly ResourceTypeListInstanceStorageConfigs ContactTraceRecords = new("CONTACT_TRACE_RECORDS");

    public static readonly ResourceTypeListInstanceStorageConfigs AgentEvents = new("AGENT_EVENTS");

    public static readonly ResourceTypeListInstanceStorageConfigs RealTimeContactAnalysisSegments = new(
        "REAL_TIME_CONTACT_ANALYSIS_SEGMENTS");

    public static readonly ResourceTypeListInstanceStorageConfigs Attachments = new("ATTACHMENTS");

    public static readonly ResourceTypeListInstanceStorageConfigs ContactEvaluations = new("CONTACT_EVALUATIONS");

    public static readonly ResourceTypeListInstanceStorageConfigs ScreenRecordings = new("SCREEN_RECORDINGS");

    public static readonly ResourceTypeListInstanceStorageConfigs RealTimeContactAnalysisChatSegments = new(
        "REAL_TIME_CONTACT_ANALYSIS_CHAT_SEGMENTS");

    public static readonly ResourceTypeListInstanceStorageConfigs RealTimeContactAnalysisVoiceSegments = new(
        "REAL_TIME_CONTACT_ANALYSIS_VOICE_SEGMENTS");

    public static readonly ResourceTypeListInstanceStorageConfigs EmailMessages = new("EMAIL_MESSAGES");

    public TResult Match<TResult>(Func<TResult> onChatTranscripts,
        Func<TResult> onCallRecordings,
        Func<TResult> onScheduledReports,
        Func<TResult> onMediaStreams,
        Func<TResult> onContactTraceRecords,
        Func<TResult> onAgentEvents,
        Func<TResult> onRealTimeContactAnalysisSegments,
        Func<TResult> onAttachments,
        Func<TResult> onContactEvaluations,
        Func<TResult> onScreenRecordings,
        Func<TResult> onRealTimeContactAnalysisChatSegments,
        Func<TResult> onRealTimeContactAnalysisVoiceSegments,
        Func<TResult> onEmailMessages,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ChatTranscripts => onChatTranscripts(),
            _ when this == CallRecordings => onCallRecordings(),
            _ when this == ScheduledReports => onScheduledReports(),
            _ when this == MediaStreams => onMediaStreams(),
            _ when this == ContactTraceRecords => onContactTraceRecords(),
            _ when this == AgentEvents => onAgentEvents(),
            _ when this == RealTimeContactAnalysisSegments => onRealTimeContactAnalysisSegments(),
            _ when this == Attachments => onAttachments(),
            _ when this == ContactEvaluations => onContactEvaluations(),
            _ when this == ScreenRecordings => onScreenRecordings(),
            _ when this == RealTimeContactAnalysisChatSegments => onRealTimeContactAnalysisChatSegments(),
            _ when this == RealTimeContactAnalysisVoiceSegments => onRealTimeContactAnalysisVoiceSegments(),
            _ when this == EmailMessages => onEmailMessages(),
            _ => otherwise(Value)
        };

    public void Match(Action onChatTranscripts,
        Action onCallRecordings,
        Action onScheduledReports,
        Action onMediaStreams,
        Action onContactTraceRecords,
        Action onAgentEvents,
        Action onRealTimeContactAnalysisSegments,
        Action onAttachments,
        Action onContactEvaluations,
        Action onScreenRecordings,
        Action onRealTimeContactAnalysisChatSegments,
        Action onRealTimeContactAnalysisVoiceSegments,
        Action onEmailMessages,
        Action<string> otherwise)
    {
        if (this == ChatTranscripts) onChatTranscripts();
        else if (this == CallRecordings) onCallRecordings();
        else if (this == ScheduledReports) onScheduledReports();
        else if (this == MediaStreams) onMediaStreams();
        else if (this == ContactTraceRecords) onContactTraceRecords();
        else if (this == AgentEvents) onAgentEvents();
        else if (this == RealTimeContactAnalysisSegments) onRealTimeContactAnalysisSegments();
        else if (this == Attachments) onAttachments();
        else if (this == ContactEvaluations) onContactEvaluations();
        else if (this == ScreenRecordings) onScreenRecordings();
        else if (this == RealTimeContactAnalysisChatSegments) onRealTimeContactAnalysisChatSegments();
        else if (this == RealTimeContactAnalysisVoiceSegments) onRealTimeContactAnalysisVoiceSegments();
        else if (this == EmailMessages) onEmailMessages();
        else otherwise(Value);
    }
}
