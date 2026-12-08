using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConnectionType>))]
public sealed class ConnectionType : OpenStringEnum<ConnectionType>
{
    private ConnectionType(string value) : base(value)
    {
    }

    public static readonly ConnectionType Websocket = new("WEBSOCKET");

    public static readonly ConnectionType ConnectionCredentials = new("CONNECTION_CREDENTIALS");

    public static readonly ConnectionType AuthenticationSession = new("AUTHENTICATION_SESSION");

    public static readonly ConnectionType WebrtcConnection = new("WEBRTC_CONNECTION");

    public TResult Match<TResult>(Func<TResult> onWebsocket,
        Func<TResult> onConnectionCredentials,
        Func<TResult> onAuthenticationSession,
        Func<TResult> onWebrtcConnection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Websocket => onWebsocket(),
            _ when this == ConnectionCredentials => onConnectionCredentials(),
            _ when this == AuthenticationSession => onAuthenticationSession(),
            _ when this == WebrtcConnection => onWebrtcConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onWebsocket,
        Action onConnectionCredentials,
        Action onAuthenticationSession,
        Action onWebrtcConnection,
        Action<string> otherwise)
    {
        if (this == Websocket) onWebsocket();
        else if (this == ConnectionCredentials) onConnectionCredentials();
        else if (this == AuthenticationSession) onAuthenticationSession();
        else if (this == WebrtcConnection) onWebrtcConnection();
        else otherwise(Value);
    }
}
