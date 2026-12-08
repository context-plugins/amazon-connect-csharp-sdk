using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The visibility setting for the workspace. Valid values are: ALL (available to all users), ASSIGNED (available only to assigned users and routing profiles), and NONE (not visible to any users).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VisibilityWorkspacesVisibilityRequest>))]
public sealed class VisibilityWorkspacesVisibilityRequest : OpenStringEnum<VisibilityWorkspacesVisibilityRequest>
{
    private VisibilityWorkspacesVisibilityRequest(string value) : base(value)
    {
    }

    public static readonly VisibilityWorkspacesVisibilityRequest All = new("ALL");

    public static readonly VisibilityWorkspacesVisibilityRequest Assigned = new("ASSIGNED");

    public static readonly VisibilityWorkspacesVisibilityRequest None = new("NONE");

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
