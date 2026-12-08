using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IntegrationTypeListIntegrationAssociations>))]
public sealed class IntegrationTypeListIntegrationAssociations : OpenStringEnum<IntegrationTypeListIntegrationAssociations>
{
    private IntegrationTypeListIntegrationAssociations(string value) : base(value)
    {
    }

    public static readonly IntegrationTypeListIntegrationAssociations Event = new("EVENT");

    public static readonly IntegrationTypeListIntegrationAssociations VoiceId = new("VOICE_ID");

    public static readonly IntegrationTypeListIntegrationAssociations PinpointApp = new("PINPOINT_APP");

    public static readonly IntegrationTypeListIntegrationAssociations WisdomAssistant = new("WISDOM_ASSISTANT");

    public static readonly IntegrationTypeListIntegrationAssociations WisdomKnowledgeBase = new(
        "WISDOM_KNOWLEDGE_BASE");

    public static readonly IntegrationTypeListIntegrationAssociations WisdomQuickResponses = new(
        "WISDOM_QUICK_RESPONSES");

    public static readonly IntegrationTypeListIntegrationAssociations QMessageTemplates = new("Q_MESSAGE_TEMPLATES");

    public static readonly IntegrationTypeListIntegrationAssociations CasesDomain = new("CASES_DOMAIN");

    public static readonly IntegrationTypeListIntegrationAssociations Application = new("APPLICATION");

    public static readonly IntegrationTypeListIntegrationAssociations FileScanner = new("FILE_SCANNER");

    public static readonly IntegrationTypeListIntegrationAssociations SesIdentity = new("SES_IDENTITY");

    public static readonly IntegrationTypeListIntegrationAssociations AnalyticsConnector = new("ANALYTICS_CONNECTOR");

    public static readonly IntegrationTypeListIntegrationAssociations CallTransferConnector = new(
        "CALL_TRANSFER_CONNECTOR");

    public static readonly IntegrationTypeListIntegrationAssociations CognitoUserPool = new("COGNITO_USER_POOL");

    public static readonly IntegrationTypeListIntegrationAssociations MessageProcessor = new("MESSAGE_PROCESSOR");

    public TResult Match<TResult>(Func<TResult> onEvent,
        Func<TResult> onVoiceId,
        Func<TResult> onPinpointApp,
        Func<TResult> onWisdomAssistant,
        Func<TResult> onWisdomKnowledgeBase,
        Func<TResult> onWisdomQuickResponses,
        Func<TResult> onQMessageTemplates,
        Func<TResult> onCasesDomain,
        Func<TResult> onApplication,
        Func<TResult> onFileScanner,
        Func<TResult> onSesIdentity,
        Func<TResult> onAnalyticsConnector,
        Func<TResult> onCallTransferConnector,
        Func<TResult> onCognitoUserPool,
        Func<TResult> onMessageProcessor,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Event => onEvent(),
            _ when this == VoiceId => onVoiceId(),
            _ when this == PinpointApp => onPinpointApp(),
            _ when this == WisdomAssistant => onWisdomAssistant(),
            _ when this == WisdomKnowledgeBase => onWisdomKnowledgeBase(),
            _ when this == WisdomQuickResponses => onWisdomQuickResponses(),
            _ when this == QMessageTemplates => onQMessageTemplates(),
            _ when this == CasesDomain => onCasesDomain(),
            _ when this == Application => onApplication(),
            _ when this == FileScanner => onFileScanner(),
            _ when this == SesIdentity => onSesIdentity(),
            _ when this == AnalyticsConnector => onAnalyticsConnector(),
            _ when this == CallTransferConnector => onCallTransferConnector(),
            _ when this == CognitoUserPool => onCognitoUserPool(),
            _ when this == MessageProcessor => onMessageProcessor(),
            _ => otherwise(Value)
        };

    public void Match(Action onEvent,
        Action onVoiceId,
        Action onPinpointApp,
        Action onWisdomAssistant,
        Action onWisdomKnowledgeBase,
        Action onWisdomQuickResponses,
        Action onQMessageTemplates,
        Action onCasesDomain,
        Action onApplication,
        Action onFileScanner,
        Action onSesIdentity,
        Action onAnalyticsConnector,
        Action onCallTransferConnector,
        Action onCognitoUserPool,
        Action onMessageProcessor,
        Action<string> otherwise)
    {
        if (this == Event) onEvent();
        else if (this == VoiceId) onVoiceId();
        else if (this == PinpointApp) onPinpointApp();
        else if (this == WisdomAssistant) onWisdomAssistant();
        else if (this == WisdomKnowledgeBase) onWisdomKnowledgeBase();
        else if (this == WisdomQuickResponses) onWisdomQuickResponses();
        else if (this == QMessageTemplates) onQMessageTemplates();
        else if (this == CasesDomain) onCasesDomain();
        else if (this == Application) onApplication();
        else if (this == FileScanner) onFileScanner();
        else if (this == SesIdentity) onSesIdentity();
        else if (this == AnalyticsConnector) onAnalyticsConnector();
        else if (this == CallTransferConnector) onCallTransferConnector();
        else if (this == CognitoUserPool) onCognitoUserPool();
        else if (this == MessageProcessor) onMessageProcessor();
        else otherwise(Value);
    }
}
