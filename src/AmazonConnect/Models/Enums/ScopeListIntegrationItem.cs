using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The scope or boundary of the integration item's applicability.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScopeListIntegrationItem>))]
public sealed class ScopeListIntegrationItem : OpenStringEnum<ScopeListIntegrationItem>
{
    private ScopeListIntegrationItem(string value) : base(value)
    {
    }

    public static readonly ScopeListIntegrationItem Profile = new("PROFILE");

    public static readonly ScopeListIntegrationItem Domain = new("DOMAIN");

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
