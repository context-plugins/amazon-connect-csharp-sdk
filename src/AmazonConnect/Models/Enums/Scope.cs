using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Indicates whether the application refreshes for each contact or refreshes only with each new browser session.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Scope>))]
public sealed class Scope : OpenStringEnum<Scope>
{
    private Scope(string value) : base(value)
    {
    }

    public static readonly Scope CrossContacts = new("CROSS_CONTACTS");

    public static readonly Scope PerContact = new("PER_CONTACT");

    public TResult Match<TResult>(Func<TResult> onCrossContacts,
        Func<TResult> onPerContact,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CrossContacts => onCrossContacts(),
            _ when this == PerContact => onPerContact(),
            _ => otherwise(Value)
        };

    public void Match(Action onCrossContacts, Action onPerContact, Action<string> otherwise)
    {
        if (this == CrossContacts) onCrossContacts();
        else if (this == PerContact) onPerContact();
        else otherwise(Value);
    }
}
