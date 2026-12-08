using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of authentication that Connect Customer uses to call the external application endpoint. You must specify an authentication type for A2A_SERVER applications. Valid values: API_KEY: Connect Customer sends an API key that is stored in the Secrets Manager secret that you specify in CredentialProviderIdentifier. CONNECT_JWT: Connect Customer issues a short-lived, signed JSON Web Token (JWT). This authentication type doesn't require a stored credential.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthType>))]
public sealed class AuthType : OpenStringEnum<AuthType>
{
    private AuthType(string value) : base(value)
    {
    }

    public static readonly AuthType ApiKey = new("API_KEY");

    public static readonly AuthType ConnectJwt = new("CONNECT_JWT");

    public TResult Match<TResult>(Func<TResult> onApiKey,
        Func<TResult> onConnectJwt,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ApiKey => onApiKey(),
            _ when this == ConnectJwt => onConnectJwt(),
            _ => otherwise(Value)
        };

    public void Match(Action onApiKey, Action onConnectJwt, Action<string> otherwise)
    {
        if (this == ApiKey) onApiKey();
        else if (this == ConnectJwt) onConnectJwt();
        else otherwise(Value);
    }
}
