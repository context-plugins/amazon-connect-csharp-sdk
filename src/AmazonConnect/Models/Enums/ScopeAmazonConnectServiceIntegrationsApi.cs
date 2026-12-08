using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Specifies whether the integration applies to profile level data (associated with profiles) or domain level data (not associated with any specific profile). The default value is PROFILE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScopeAmazonConnectServiceIntegrationsApi>))]
public sealed class ScopeAmazonConnectServiceIntegrationsApi : OpenStringEnum<ScopeAmazonConnectServiceIntegrationsApi>
{
    private ScopeAmazonConnectServiceIntegrationsApi(string value) : base(value)
    {
    }

    public static readonly ScopeAmazonConnectServiceIntegrationsApi Profile = new("PROFILE");

    public static readonly ScopeAmazonConnectServiceIntegrationsApi Domain = new("DOMAIN");

    public TResult Match<TResult>(Func<TResult> onProfile, Func<TResult> onDomain, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Profile => onProfile(),
            _ when this == Domain => onDomain(),
            _ => otherwise(Value)
        };

    public void Match(Action onProfile, Action onDomain, Action<string> otherwise)
    {
        if (this == Profile) onProfile();
        else if (this == Domain) onDomain();
        else otherwise(Value);
    }
}
