using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeAmazonConnectServiceMetricsApi>))]
public sealed class ResourceTypeAmazonConnectServiceMetricsApi : OpenStringEnum<ResourceTypeAmazonConnectServiceMetricsApi>
{
    private ResourceTypeAmazonConnectServiceMetricsApi(string value) : base(value)
    {
    }

    public static readonly ResourceTypeAmazonConnectServiceMetricsApi Contact = new("CONTACT");

    public static readonly ResourceTypeAmazonConnectServiceMetricsApi ContactFlow = new("CONTACT_FLOW");

    public static readonly ResourceTypeAmazonConnectServiceMetricsApi Instance = new("INSTANCE");

    public static readonly ResourceTypeAmazonConnectServiceMetricsApi Participant = new("PARTICIPANT");

    public static readonly ResourceTypeAmazonConnectServiceMetricsApi HierarchyLevel = new("HIERARCHY_LEVEL");

    public static readonly ResourceTypeAmazonConnectServiceMetricsApi HierarchyGroup = new("HIERARCHY_GROUP");

    public static readonly ResourceTypeAmazonConnectServiceMetricsApi User = new("USER");

    public static readonly ResourceTypeAmazonConnectServiceMetricsApi PhoneNumber = new("PHONE_NUMBER");

    public TResult Match<TResult>(Func<TResult> onContact,
        Func<TResult> onContactFlow,
        Func<TResult> onInstance,
        Func<TResult> onParticipant,
        Func<TResult> onHierarchyLevel,
        Func<TResult> onHierarchyGroup,
        Func<TResult> onUser,
        Func<TResult> onPhoneNumber,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Contact => onContact(),
            _ when this == ContactFlow => onContactFlow(),
            _ when this == Instance => onInstance(),
            _ when this == Participant => onParticipant(),
            _ when this == HierarchyLevel => onHierarchyLevel(),
            _ when this == HierarchyGroup => onHierarchyGroup(),
            _ when this == User => onUser(),
            _ when this == PhoneNumber => onPhoneNumber(),
            _ => otherwise(Value)
        };

    public void Match(Action onContact,
        Action onContactFlow,
        Action onInstance,
        Action onParticipant,
        Action onHierarchyLevel,
        Action onHierarchyGroup,
        Action onUser,
        Action onPhoneNumber,
        Action<string> otherwise)
    {
        if (this == Contact) onContact();
        else if (this == ContactFlow) onContactFlow();
        else if (this == Instance) onInstance();
        else if (this == Participant) onParticipant();
        else if (this == HierarchyLevel) onHierarchyLevel();
        else if (this == HierarchyGroup) onHierarchyGroup();
        else if (this == User) onUser();
        else if (this == PhoneNumber) onPhoneNumber();
        else otherwise(Value);
    }
}
