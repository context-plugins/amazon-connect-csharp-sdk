using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Controls who can access the workspace. Valid values are: ALL (all users), ASSIGNED (only assigned users and routing profiles), and NONE (not visible).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VisibilityAmazonConnectServiceWorkspacesApi>))]
public sealed class VisibilityAmazonConnectServiceWorkspacesApi : OpenStringEnum<VisibilityAmazonConnectServiceWorkspacesApi>
{
    private VisibilityAmazonConnectServiceWorkspacesApi(string value) : base(value)
    {
    }

    public static readonly VisibilityAmazonConnectServiceWorkspacesApi All = new("ALL");

    public static readonly VisibilityAmazonConnectServiceWorkspacesApi Assigned = new("ASSIGNED");

    public static readonly VisibilityAmazonConnectServiceWorkspacesApi None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onAssigned,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Assigned => onAssigned(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onAssigned, Action onNone, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Assigned) onAssigned();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
