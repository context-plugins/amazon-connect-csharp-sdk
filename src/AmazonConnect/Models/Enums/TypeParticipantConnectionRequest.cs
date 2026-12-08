using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeParticipantConnectionRequest>))]
public sealed class TypeParticipantConnectionRequest : OpenStringEnum<TypeParticipantConnectionRequest>
{
    private TypeParticipantConnectionRequest(string value) : base(value)
    {
    }

    public static readonly TypeParticipantConnectionRequest Websocket = new("WEBSOCKET");

    public static readonly TypeParticipantConnectionRequest ConnectionCredentials = new("CONNECTION_CREDENTIALS");

    public static readonly TypeParticipantConnectionRequest WebrtcConnection = new("WEBRTC_CONNECTION");

    public TResult Match<TResult>(Func<TResult> onWebsocket,
        Func<TResult> onConnectionCredentials,
        Func<TResult> onWebrtcConnection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Websocket => onWebsocket(),
            _ when this == ConnectionCredentials => onConnectionCredentials(),
            _ when this == WebrtcConnection => onWebrtcConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onWebsocket,
        Action onConnectionCredentials,
        Action onWebrtcConnection,
        Action<string> otherwise)
    {
        if (this == Websocket) onWebsocket();
        else if (this == ConnectionCredentials) onConnectionCredentials();
        else if (this == WebrtcConnection) onWebrtcConnection();
        else otherwise(Value);
    }
}
