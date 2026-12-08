using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The identity management type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IdentityManagementType>))]
public sealed class IdentityManagementType : OpenStringEnum<IdentityManagementType>
{
    private IdentityManagementType(string value) : base(value)
    {
    }

    public static readonly IdentityManagementType Saml = new("SAML");

    public static readonly IdentityManagementType ConnectManaged = new("CONNECT_MANAGED");

    public static readonly IdentityManagementType ExistingDirectory = new("EXISTING_DIRECTORY");

    public TResult Match<TResult>(Func<TResult> onSaml,
        Func<TResult> onConnectManaged,
        Func<TResult> onExistingDirectory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Saml => onSaml(),
            _ when this == ConnectManaged => onConnectManaged(),
            _ when this == ExistingDirectory => onExistingDirectory(),
            _ => otherwise(Value)
        };

    public void Match(Action onSaml, Action onConnectManaged, Action onExistingDirectory, Action<string> otherwise)
    {
        if (this == Saml) onSaml();
        else if (this == ConnectManaged) onConnectManaged();
        else if (this == ExistingDirectory) onExistingDirectory();
        else otherwise(Value);
    }
}
